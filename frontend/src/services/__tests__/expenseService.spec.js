import { describe, it, expect, vi, beforeEach, beforeAll } from 'vitest'
import axios from 'axios'

let expenseService

// Simple mock API instance returned by axios.create()
const mockApi = {
  interceptors: {
    request: {
      use: vi.fn()
    }
  },
  get: vi.fn(),
  post: vi.fn(),
  put: vi.fn(),
  delete: vi.fn()
}

// Instead of using a hoisted vi.mock factory that references mockApi (causes
// "access before initialization"), spy on axios.create before dynamically
// importing the service module. This lets the service's module-level
// axios.create call use our mockApi instance.

describe('expenseService (fix)', () => {
  const mockExpenses = [
    { id: 1, description: 'Test 1', amount: 100, categoryId: 1 },
    { id: 2, description: 'Test 2', amount: 200, categoryId: 2 }
  ]

  beforeEach(() => {
    vi.clearAllMocks()
  })

  beforeAll(async () => {
    // Make axios.create return our mock instance
    vi.spyOn(axios, 'create').mockImplementation(() => mockApi)
    // Now import the module under test so its axios.create call uses mockApi
    expenseService = await import('../expenseService')
  })

  it('getPagedExpenses should fetch expenses with pagination', async () => {
    const mockData = {
      items: mockExpenses,
      totalItems: 2,
      pageSize: 10,
      currentPage: 1,
      totalPages: 1
    }
    mockApi.get.mockResolvedValueOnce({ data: mockData })

    const result = await expenseService.getPagedExpenses(1, 10)

    expect(result).toEqual(mockData)
    expect(mockApi.get).toHaveBeenCalledWith(
      '/api/expenses',
      expect.objectContaining({ params: { page: 1, pageSize: 10 } })
    )
  })

  it('createExpense should send POST request with expense data', async () => {
    const newExpense = {
      description: 'New Expense',
      amount: 150,
      date: '2025-11-09',
      categoryId: 1
    }
    const mockData = { ...newExpense, id: 3 }
    mockApi.post.mockResolvedValueOnce({ data: mockData })

    const result = await expenseService.createExpense(newExpense)

    expect(result.id).toBe(3)
    expect(result.description).toBe(newExpense.description)
    expect(mockApi.post).toHaveBeenCalledWith('/api/expenses', newExpense)
  })

  it('updateExpense should send PUT request with updated data', async () => {
    const updatedExpense = {
      id: 1,
      description: 'Updated Expense',
      amount: 175,
      date: '2025-11-09',
      categoryId: 2
    }
    mockApi.put.mockResolvedValueOnce({ data: updatedExpense })

    const result = await expenseService.updateExpense(updatedExpense)

    expect(result.description).toBe(updatedExpense.description)
    expect(mockApi.put).toHaveBeenCalledWith(`/api/expenses/${updatedExpense.id}`, updatedExpense)
  })

  it('deleteExpense should send DELETE request', async () => {
    const expenseId = 1
    mockApi.delete.mockResolvedValueOnce({ data: null })

    await expenseService.deleteExpense(expenseId)

    expect(mockApi.delete).toHaveBeenCalledWith(`/api/expenses/${expenseId}`)
  })

  it('getCategories should fetch categories list', async () => {
    const mockCategories = [
      { id: 1, name: 'Category 1' },
      { id: 2, name: 'Category 2' }
    ]
    mockApi.get.mockResolvedValueOnce({ data: mockCategories })

    const result = await expenseService.getCategories()

    expect(result).toHaveLength(2)
    expect(result[0].name).toBe('Category 1')
    expect(mockApi.get).toHaveBeenCalledWith('/api/categories')
  })

  it('should handle API errors', async () => {
    const error = new Error('API Error')
    mockApi.get.mockRejectedValueOnce(error)

    await expect(expenseService.getPagedExpenses(1, 10)).rejects.toThrow('API Error')
  })

  it('should handle API errors appropriately', async () => {
    const error = new Error('Network Error')
    mockApi.post.mockRejectedValueOnce(error)

    await expect(expenseService.createExpense({})).rejects.toThrow('Network Error')
  })
})
