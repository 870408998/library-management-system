<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { showToast } from 'vant'
import { availabilityText, createReservation, listBooks, listReaders, login, logout } from './api'
import type { Book, Reader, Reservation } from './types'

const token = ref(localStorage.getItem('library_mobile_token') ?? '')
const userName = ref('reader')
const password = ref('reader123')
const keyword = ref('')
const loading = ref(false)
const books = ref<Book[]>([])
const readers = ref<Reader[]>([])
const selectedReaderId = ref<number>()
const latestReservation = ref<Reservation | null>(null)

const featuredBooks = computed(() => books.value.slice(0, 6))
const selectedReader = computed(() => readers.value.find((reader) => reader.id === selectedReaderId.value))

async function signIn() {
  loading.value = true
  try {
    const result = await login(userName.value, password.value)
    token.value = result.token
    showToast(`欢迎，${result.displayName}`)
    await refreshData()
  } finally {
    loading.value = false
  }
}

function signOut() {
  logout()
  token.value = ''
}

async function refreshData() {
  if (!token.value) return
  loading.value = true
  try {
    const [bookData, readerData] = await Promise.all([listBooks(keyword.value), listReaders()])
    books.value = bookData
    readers.value = readerData
    if (!selectedReaderId.value && readerData[0]) selectedReaderId.value = readerData[0].id
  } finally {
    loading.value = false
  }
}

async function reserve(book: Book) {
  if (!selectedReaderId.value) {
    showToast('请先选择读者档案')
    return
  }
  latestReservation.value = await createReservation(selectedReaderId.value, book.id)
  showToast('预约已提交')
}

onMounted(refreshData)
</script>

<template>
  <main v-if="!token" class="mobile-login">
    <section class="hero">
      <p>LIBRARY ORBIT</p>
      <h1>星图图书馆</h1>
      <span>移动借阅入口</span>
    </section>
    <van-form class="login-form" @submit="signIn">
      <van-field v-model="userName" name="账号" label="账号" placeholder="reader" />
      <van-field v-model="password" name="密码" label="密码" type="password" placeholder="reader123" />
      <van-button block type="primary" native-type="submit" :loading="loading">进入移动端</van-button>
    </van-form>
  </main>

  <main v-else class="mobile-shell">
    <header class="mobile-top">
      <div>
        <p>星图图书馆</p>
        <h1>发现馆藏</h1>
      </div>
      <van-button size="small" plain type="primary" @click="signOut">退出</van-button>
    </header>

    <van-search v-model="keyword" placeholder="搜索书名、作者、ISBN" shape="round" @search="refreshData" @clear="refreshData" />

    <section class="reader-strip">
      <span>当前读者</span>
      <van-dropdown-menu>
        <van-dropdown-item v-model="selectedReaderId" :options="readers.map((reader) => ({ text: reader.name, value: reader.id }))" />
      </van-dropdown-menu>
      <strong>{{ selectedReader?.phone }}</strong>
    </section>

    <section class="signal">
      <article>
        <span>馆藏</span>
        <strong>{{ books.length }}</strong>
      </article>
      <article>
        <span>可借</span>
        <strong>{{ books.reduce((total, book) => total + book.availableCopies, 0) }}</strong>
      </article>
      <article>
        <span>读者</span>
        <strong>{{ readers.length }}</strong>
      </article>
    </section>

    <section v-if="latestReservation" class="reservation-banner">
      <span>预约已提交</span>
      <strong>{{ latestReservation.bookTitle }}</strong>
    </section>

    <van-list :loading="loading" loading-text="正在加载馆藏">
      <article v-for="book in featuredBooks" :key="book.id" class="book-card">
        <div class="cover">
          <span>{{ book.categoryName }}</span>
        </div>
        <div class="book-info">
          <h2>{{ book.title }}</h2>
          <p>{{ book.author }} · {{ book.publishedYear ?? '未知年份' }}</p>
          <small>{{ book.description || '暂无简介' }}</small>
          <div class="book-actions">
            <van-tag :type="book.availableCopies > 0 ? 'success' : 'warning'">{{ availabilityText(book) }}</van-tag>
            <van-button size="small" type="primary" @click="reserve(book)">预约</van-button>
          </div>
        </div>
      </article>
    </van-list>
  </main>
</template>
