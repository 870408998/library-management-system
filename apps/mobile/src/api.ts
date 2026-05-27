import axios from 'axios'
import type { Book, LoginResponse, Reader, Reservation } from './types'

const api = axios.create({ baseURL: '/api' })

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('library_mobile_token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

export async function login(userName: string, password: string) {
  const { data } = await api.post<LoginResponse>('/auth/login', { userName, password })
  localStorage.setItem('library_mobile_token', data.token)
  return data
}

export function logout() {
  localStorage.removeItem('library_mobile_token')
}

export async function listBooks(keyword = '') {
  return (await api.get<Book[]>('/books', { params: { keyword } })).data
}

export async function listReaders() {
  return (await api.get<Reader[]>('/readers')).data
}

export async function createReservation(readerId: number, bookId: number) {
  return (await api.post<Reservation>('/reservations', { readerId, bookId })).data
}

export function availabilityText(book: Pick<Book, 'availableCopies'>) {
  return book.availableCopies > 0 ? `可借 ${book.availableCopies} 本` : '当前需预约'
}
