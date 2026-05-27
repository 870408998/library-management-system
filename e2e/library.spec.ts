import { expect, test } from '@playwright/test'

test('admin can sign in and view management workspace', async ({ page }) => {
  await page.setViewportSize({ width: 1440, height: 900 })
  await page.goto(process.env.ADMIN_URL ?? 'http://localhost:8080/admin/')
  await page.getByLabel('账号').fill('admin')
  await page.getByLabel('密码').fill('admin123')
  await page.getByRole('button', { name: '进入管理台' }).click()

  await expect(page.getByRole('heading', { name: '作品级图书管理系统' })).toBeVisible()
  await expect(page.getByText('藏书种类')).toBeVisible()
  await page.getByText('图书入库').click()
  await expect(page.getByRole('heading', { name: '馆藏列表' })).toBeVisible()
})

test('mobile reader can sign in and submit reservation', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 })
  await page.goto(process.env.MOBILE_URL ?? 'http://localhost:8080/m/')
  await page.getByLabel('账号').fill('reader')
  await page.getByLabel('密码').fill('reader123')
  await page.getByRole('button', { name: '进入移动端' }).click()

  await expect(page.getByRole('heading', { name: '发现馆藏' })).toBeVisible()
  await page.getByRole('button', { name: '预约' }).first().click()
  await expect(page.locator('.reservation-banner').getByText('预约已提交')).toBeVisible()
})
