import { describe, it, expect, vi, beforeEach } from 'vitest'
import * as auth from '../authService'

describe('authService', () => {
  beforeEach(() => {
    vi.clearAllMocks()
    window.sessionStorage.clear()
  })

  it('should store and retrieve token', () => {
    const token = 'test-token'
    
    auth.saveToken(token)
    const retrievedToken = auth.getToken()

    expect(retrievedToken).toBe(token)
  })

  it('should clear token on clearToken', () => {
    auth.saveToken('test-token')

    auth.clearToken()

    expect(auth.getToken()).toBeNull()
  })

  it('isAuthenticated should return true when token exists', () => {
    auth.saveToken('test-token')

    const result = auth.isAuthenticated()

    expect(result).toBe(true)
  })

  it('isAuthenticated should return false when no token exists', () => {
    const result = auth.isAuthenticated()

    expect(result).toBe(false)
  })

  it('getUserId should extract userId from valid JWT', () => {
    const token = 'header.' + btoa(JSON.stringify({ sub: 'user123' })) + '.signature'
    auth.saveToken(token)

    const userId = auth.getUserId()

    expect(userId).toBe('user123')
  })

  it('getUserId should return null for invalid token', () => {
    auth.saveToken('invalid.token')

    const userId = auth.getUserId()

    expect(userId).toBeNull()
  })
})