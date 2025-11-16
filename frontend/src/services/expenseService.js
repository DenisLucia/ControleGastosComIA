import axios from 'axios'
import authService from './authService'

/**
 * Serviço responsável por interagir com a API de despesas.
 * A baseURL deve ser configurada via variáveis de ambiente em produção.
 */
const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000',
  headers: {
    'Content-Type': 'application/json'
  }
})

// Interceptor para incluir token JWT automaticamente
api.interceptors.request.use(config => {
  const token = authService.getToken()
  if (token) {
    config.headers = config.headers || {}
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
}, error => Promise.reject(error))

/**
 * Busca todas as despesas de um usuário.
 * @param {string} userId - ID do usuário.
 * @returns {Promise<Array>} Lista de despesas.
 * @throws {Error} Se a requisição falhar.
 */
export async function getExpensesByUser(userId) {
  if (!userId) throw new Error('userId is required')
  const response = await api.get(`/api/expenses`, { params: { userId } })
  return response.data
}

export async function getPagedExpenses(page = 1, pageSize = 10, sortBy = null, ascending = false, search = null) {
  const params = { page, pageSize }
  if (sortBy) params.sortBy = sortBy
  if (ascending) params.ascending = ascending
  if (search) params.search = search

  const response = await api.get(`/api/expenses`, { params })
  return response.data // { items, total }
}

/**
 * Busca uma despesa por ID.
 * @param {number} id - ID da despesa.
 * @returns {Promise<Object>} Despesa encontrada.
 */
export async function getExpenseById(id) {
  const response = await api.get(`/api/expenses/${id}`)
  return response.data
}

/**
 * Cria uma nova despesa.
 * @param {Object} expense - Objeto despesa.
 * @param {string} userId - ID do usuário.
 * @returns {Promise<Object>} Despesa criada.
 */
export async function createExpense(expense) {
  const response = await api.post(`/api/expenses`, expense)
  return response.data
}

/**
 * Atualiza uma despesa existente.
 * @param {Object} expense - DTO com os dados atualizados.
 * @returns {Promise<Object>} Despesa atualizada.
 */
export async function updateExpense(expense) {
  const response = await api.put(`/api/expenses/${expense.id}`, expense)
  return response.data
}

/**
 * Deleta uma despesa por ID.
 * @param {number} id - ID da despesa.
 * @returns {Promise<void>} 
 */
export async function deleteExpense(id) {
  await api.delete(`/api/expenses/${id}`)
}

export async function getCategories() {
  const response = await api.get(`/api/categories`)
  return response.data
}

export default {
  getExpensesByUser,
  getExpenseById,
  createExpense,
  updateExpense,
  deleteExpense
}
