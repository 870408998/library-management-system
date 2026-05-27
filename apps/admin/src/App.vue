<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { ElMessage } from 'element-plus'
import {
  Collection,
  DataAnalysis,
  Finished,
  Reading,
  Refresh,
  Search,
  Tickets,
  User,
  Van
} from '@element-plus/icons-vue'
import {
  completeReservation,
  createBook,
  createLoan,
  createReader,
  getDashboard,
  listBooks,
  listLoans,
  listReaders,
  listReservations,
  login,
  logout,
  returnLoan,
  statusType
} from './api'
import type { Book, Dashboard, Loan, Reader, Reservation } from './types'

type Section = 'dashboard' | 'books' | 'readers' | 'loans' | 'reservations'

const token = ref(localStorage.getItem('library_admin_token') ?? '')
const userName = ref('admin')
const password = ref('admin123')
const loading = ref(false)
const activeSection = ref<Section>('dashboard')
const keyword = ref('')

const dashboard = ref<Dashboard | null>(null)
const books = ref<Book[]>([])
const readers = ref<Reader[]>([])
const loans = ref<Loan[]>([])
const reservations = ref<Reservation[]>([])

const bookForm = reactive({
  title: '',
  isbn: '',
  author: '',
  categoryName: '技术',
  publishedYear: new Date().getFullYear(),
  totalCopies: 2,
  coverUrl: '',
  description: ''
})

const readerForm = reactive({
  name: '',
  email: '',
  phone: ''
})

const loanForm = reactive({
  readerId: undefined as number | undefined,
  bookId: undefined as number | undefined,
  days: 14
})

const stats = computed(() => [
  { label: '藏书种类', value: dashboard.value?.totalBooks ?? 0, icon: Collection, tone: 'blue' },
  { label: '可借副本', value: dashboard.value?.availableCopies ?? 0, icon: Reading, tone: 'green' },
  { label: '在借数量', value: dashboard.value?.activeLoans ?? 0, icon: Van, tone: 'orange' },
  { label: '逾期提醒', value: dashboard.value?.overdueLoans ?? 0, icon: Tickets, tone: 'red' }
])

const availableBooks = computed(() => books.value.filter((book) => book.availableCopies > 0))

async function signIn() {
  loading.value = true
  try {
    const result = await login(userName.value, password.value)
    token.value = result.token
    ElMessage.success(`欢迎回来，${result.displayName}`)
    await refreshAll()
  } finally {
    loading.value = false
  }
}

function signOut() {
  logout()
  token.value = ''
}

async function refreshAll() {
  if (!token.value) return
  loading.value = true
  try {
    const [dashboardData, bookData, readerData, loanData, reservationData] = await Promise.all([
      getDashboard(),
      listBooks(keyword.value),
      listReaders(),
      listLoans(),
      listReservations()
    ])
    dashboard.value = dashboardData
    books.value = bookData
    readers.value = readerData
    loans.value = loanData
    reservations.value = reservationData
    if (!loanForm.readerId && readerData[0]) loanForm.readerId = readerData[0].id
    if (!loanForm.bookId && bookData[0]) loanForm.bookId = bookData[0].id
  } finally {
    loading.value = false
  }
}

function selectSection(index: string) {
  activeSection.value = index as Section
}

async function submitBook() {
  await createBook(bookForm)
  ElMessage.success('图书已入库')
  Object.assign(bookForm, {
    title: '',
    isbn: '',
    author: '',
    categoryName: '技术',
    publishedYear: new Date().getFullYear(),
    totalCopies: 2,
    coverUrl: '',
    description: ''
  })
  await refreshAll()
}

async function submitReader() {
  await createReader(readerForm)
  ElMessage.success('读者已登记')
  Object.assign(readerForm, { name: '', email: '', phone: '' })
  await refreshAll()
}

async function submitLoan() {
  if (!loanForm.readerId || !loanForm.bookId) {
    ElMessage.warning('请选择读者和图书')
    return
  }
  await createLoan({ readerId: loanForm.readerId, bookId: loanForm.bookId, days: loanForm.days })
  ElMessage.success('借阅已登记')
  await refreshAll()
}

async function finishLoan(id: number) {
  await returnLoan(id)
  ElMessage.success('还书已完成')
  await refreshAll()
}

async function finishReservation(id: number) {
  await completeReservation(id)
  ElMessage.success('预约已处理')
  await refreshAll()
}

function formatDate(value: string) {
  return new Date(value).toLocaleDateString('zh-CN', { month: '2-digit', day: '2-digit' })
}

onMounted(refreshAll)
</script>

<template>
  <main v-if="!token" class="login-shell">
    <section class="login-visual">
      <p class="eyebrow">LIBRARY ORBIT</p>
      <h1>星图图书馆</h1>
      <p>把馆藏、读者、借阅和预约汇入一个可上线的全栈管理系统。</p>
      <div class="orbital">
        <span v-for="index in 6" :key="index" />
      </div>
    </section>
    <section class="login-panel">
      <h2>管理员登录</h2>
      <el-form label-position="top" @submit.prevent="signIn">
        <el-form-item label="账号">
          <el-input v-model="userName" size="large" autocomplete="username" />
        </el-form-item>
        <el-form-item label="密码">
          <el-input v-model="password" size="large" type="password" autocomplete="current-password" show-password />
        </el-form-item>
        <el-button type="primary" size="large" :loading="loading" @click="signIn">进入管理台</el-button>
      </el-form>
      <p class="hint">默认账号：admin / admin123</p>
    </section>
  </main>

  <el-container v-else class="app-shell">
    <el-aside width="248px" class="side">
      <div class="brand">
        <span>星图</span>
        <strong>图书馆</strong>
      </div>
      <el-menu :default-active="activeSection" class="nav" background-color="transparent" text-color="#9fb2c8" active-text-color="#ffffff" @select="selectSection">
        <el-menu-item index="dashboard"><el-icon><DataAnalysis /></el-icon>总览</el-menu-item>
        <el-menu-item index="books"><el-icon><Collection /></el-icon>图书入库</el-menu-item>
        <el-menu-item index="readers"><el-icon><User /></el-icon>读者管理</el-menu-item>
        <el-menu-item index="loans"><el-icon><Van /></el-icon>借还登记</el-menu-item>
        <el-menu-item index="reservations"><el-icon><Tickets /></el-icon>预约处理</el-menu-item>
      </el-menu>
    </el-aside>

    <el-container>
      <el-header class="topbar">
        <div>
          <p class="eyebrow">Library Control Center</p>
          <h1>作品级图书管理系统</h1>
        </div>
        <div class="top-actions">
          <el-button :icon="Refresh" @click="refreshAll">刷新</el-button>
          <el-button type="danger" plain @click="signOut">退出</el-button>
        </div>
      </el-header>

      <el-main v-loading="loading" class="content">
        <section v-if="activeSection === 'dashboard'" class="section">
          <div class="stat-grid">
            <article v-for="item in stats" :key="item.label" class="stat-card" :class="item.tone">
              <el-icon><component :is="item.icon" /></el-icon>
              <span>{{ item.label }}</span>
              <strong>{{ item.value }}</strong>
            </article>
          </div>

          <div class="dashboard-grid">
            <section class="panel">
              <div class="panel-title">
                <h2>近 30 天借阅趋势</h2>
                <el-tag type="success">实时统计</el-tag>
              </div>
              <div class="trend">
                <div v-for="point in dashboard?.borrowTrend.slice(-14)" :key="point.date" class="trend-bar">
                  <span :style="{ height: `${Math.max(point.count * 22, 8)}px` }" />
                  <small>{{ point.date }}</small>
                </div>
              </div>
            </section>

            <section class="panel">
              <div class="panel-title">
                <h2>热门图书</h2>
                <el-tag>Top 5</el-tag>
              </div>
              <el-table :data="dashboard?.popularBooks ?? []" height="260">
                <el-table-column prop="title" label="书名" min-width="180" />
                <el-table-column prop="count" label="借阅次数" width="100" />
              </el-table>
            </section>
          </div>
        </section>

        <section v-if="activeSection === 'books'" class="section split">
          <section class="panel form-panel">
            <h2>图书入库</h2>
            <el-form label-position="top">
              <el-form-item label="书名"><el-input v-model="bookForm.title" /></el-form-item>
              <el-form-item label="ISBN"><el-input v-model="bookForm.isbn" /></el-form-item>
              <el-form-item label="作者"><el-input v-model="bookForm.author" /></el-form-item>
              <el-form-item label="分类"><el-input v-model="bookForm.categoryName" /></el-form-item>
              <div class="form-row">
                <el-form-item label="出版年"><el-input-number v-model="bookForm.publishedYear" :min="1900" :max="2100" /></el-form-item>
                <el-form-item label="副本数"><el-input-number v-model="bookForm.totalCopies" :min="1" :max="99" /></el-form-item>
              </div>
              <el-form-item label="封面 URL"><el-input v-model="bookForm.coverUrl" /></el-form-item>
              <el-form-item label="简介"><el-input v-model="bookForm.description" type="textarea" :rows="3" /></el-form-item>
              <el-button type="primary" :icon="Finished" @click="submitBook">保存入库</el-button>
            </el-form>
          </section>

          <section class="panel table-panel">
            <div class="panel-title">
              <h2>馆藏列表</h2>
              <el-input v-model="keyword" class="search" placeholder="搜索书名、作者、ISBN" :prefix-icon="Search" @change="refreshAll" />
            </div>
            <el-table :data="books" height="620">
              <el-table-column prop="title" label="书名" min-width="190" />
              <el-table-column prop="author" label="作者" width="130" />
              <el-table-column prop="categoryName" label="分类" width="100" />
              <el-table-column label="库存" width="120">
                <template #default="{ row }">{{ row.availableCopies }} / {{ row.totalCopies }}</template>
              </el-table-column>
              <el-table-column prop="status" label="状态" width="100">
                <template #default="{ row }"><el-tag :type="statusType(row.status)">{{ row.status }}</el-tag></template>
              </el-table-column>
            </el-table>
          </section>
        </section>

        <section v-if="activeSection === 'readers'" class="section split">
          <section class="panel form-panel">
            <h2>登记读者</h2>
            <el-form label-position="top">
              <el-form-item label="姓名"><el-input v-model="readerForm.name" /></el-form-item>
              <el-form-item label="邮箱"><el-input v-model="readerForm.email" /></el-form-item>
              <el-form-item label="手机号"><el-input v-model="readerForm.phone" /></el-form-item>
              <el-button type="primary" :icon="User" @click="submitReader">保存读者</el-button>
            </el-form>
          </section>
          <section class="panel table-panel">
            <h2>读者档案</h2>
            <el-table :data="readers" height="620">
              <el-table-column prop="name" label="姓名" />
              <el-table-column prop="email" label="邮箱" min-width="190" />
              <el-table-column prop="phone" label="手机号" />
              <el-table-column prop="status" label="状态">
                <template #default="{ row }"><el-tag :type="statusType(row.status)">{{ row.status }}</el-tag></template>
              </el-table-column>
            </el-table>
          </section>
        </section>

        <section v-if="activeSection === 'loans'" class="section split">
          <section class="panel form-panel">
            <h2>借阅登记</h2>
            <el-form label-position="top">
              <el-form-item label="读者">
                <el-select v-model="loanForm.readerId" filterable>
                  <el-option v-for="reader in readers" :key="reader.id" :label="reader.name" :value="reader.id" />
                </el-select>
              </el-form-item>
              <el-form-item label="图书">
                <el-select v-model="loanForm.bookId" filterable>
                  <el-option v-for="book in availableBooks" :key="book.id" :label="`${book.title}（剩余 ${book.availableCopies}）`" :value="book.id" />
                </el-select>
              </el-form-item>
              <el-form-item label="借阅天数"><el-input-number v-model="loanForm.days" :min="1" :max="60" /></el-form-item>
              <el-button type="primary" :icon="Van" @click="submitLoan">确认借出</el-button>
            </el-form>
          </section>

          <section class="panel table-panel">
            <h2>借阅流水</h2>
            <el-table :data="loans" height="620">
              <el-table-column prop="bookTitle" label="图书" min-width="190" />
              <el-table-column prop="readerName" label="读者" width="110" />
              <el-table-column label="到期日" width="120">
                <template #default="{ row }">{{ formatDate(row.dueAt) }}</template>
              </el-table-column>
              <el-table-column prop="status" label="状态" width="100">
                <template #default="{ row }"><el-tag :type="statusType(row.status)">{{ row.status }}</el-tag></template>
              </el-table-column>
              <el-table-column label="操作" width="110">
                <template #default="{ row }">
                  <el-button v-if="row.status !== 'Returned'" type="primary" link @click="finishLoan(row.id)">还书</el-button>
                </template>
              </el-table-column>
            </el-table>
          </section>
        </section>

        <section v-if="activeSection === 'reservations'" class="section">
          <section class="panel">
            <h2>预约处理</h2>
            <el-table :data="reservations" height="680">
              <el-table-column prop="bookTitle" label="图书" min-width="220" />
              <el-table-column prop="readerName" label="读者" width="140" />
              <el-table-column label="创建时间" width="150">
                <template #default="{ row }">{{ formatDate(row.createdAt) }}</template>
              </el-table-column>
              <el-table-column prop="status" label="状态" width="110">
                <template #default="{ row }"><el-tag :type="statusType(row.status)">{{ row.status }}</el-tag></template>
              </el-table-column>
              <el-table-column label="操作" width="140">
                <template #default="{ row }">
                  <el-button v-if="row.status === 'Pending'" type="primary" link @click="finishReservation(row.id)">完成预约</el-button>
                </template>
              </el-table-column>
            </el-table>
          </section>
        </section>
      </el-main>
    </el-container>
  </el-container>
</template>
