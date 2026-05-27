export interface LoginResponse {
  token: string
  userName: string
  role: string
  displayName: string
}

export interface Book {
  id: number
  title: string
  isbn: string
  author: string
  categoryName: string
  totalCopies: number
  availableCopies: number
  status: string
  publishedYear?: number
  coverUrl: string
  description: string
}

export interface Reader {
  id: number
  name: string
  email: string
  phone: string
  status: string
}

export interface Reservation {
  id: number
  readerId: number
  bookId: number
  bookTitle: string
  readerName: string
  status: string
  createdAt: string
}
