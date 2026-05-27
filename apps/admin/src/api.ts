import axios from 'axios'
import type { Book, Dashboard, Loan, LoginResponse, Reader, Reservation } from './types'

const api = axios.create({ baseURL: '/api' })

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('library_admin_token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

export async function login(userName: string, password: string) {
  const { data } = await api.post<LoginResponse>('/auth/login', { userName, password })
  localStorage.setItem('library_admin_token', data.token)
  return data
}

export function logout() {
  localStorage.removeItem('library_admin_token')
}

export async function getDashboard() {
  return (await api.get<Dashboard>('/dashboard')).data
}

export async function listBooks(keyword = '') {
  return (await api.get<Book[]>('/books', { params: { keyword } })).data
}

export async function createBook(payload: {
  title: string
  isbn: string
  author: string
  categoryName: string
  publishedYear?: number
  totalCopies: number
  coverUrl: string
  description: string
}) {
  return (await api.post<Book>('/books', payload)).data
}

export async function listReaders() {
  return (await api.get<Reader[]>('/readers')).data
}

export async function createReader(payload: { name: string; email: string; phone: string }) {
  return (await api.post<Reader>('/readers', payload)).data
}

export async function listLoans() {
  return (await api.get<Loan[]>('/loans')).data
}

export async function createLoan(payload: { readerId: number; bookId: number; days: number }) {
  return (await api.post<Loan>('/loans', payload)).data
}

export async function returnLoan(id: number) {
  return (await api.post<Loan>(`/loans/${id}/return`)).data
}

export async function listReservations() {
  return (await api.get<Reservation[]>('/reservations')).data
}

export async function completeReservation(id: number) {
  return (await api.post<Reservation>(`/reservations/${id}/complete`)).data
}

export function statusType(status: string): 'success' | 'warning' | 'danger' | 'info' {
  if (status === 'Returned' || status === 'Completed' || status === 'Active') return 'success'
  if (status === 'Borrowed' || status === 'Pending') return 'warning'
  if (status === 'Overdue') return 'danger'
  return 'info'
}
