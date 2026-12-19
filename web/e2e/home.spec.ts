import { expect, test } from '@playwright/test'
import { gotoHydrated } from './support/navigation'

test.describe('Home page', () => {
  test('shows the selected work and opens a featured project', async ({ page }) => {
    await gotoHydrated(page, '/')

    const featured = page.getByTestId('featured-projects').getByTestId('project-card')
    await expect(featured.first()).toBeVisible()

    await featured.first().click()
    await expect(page).toHaveURL(/\/projects\/[^/]+$/)
  })

  test('states the role and availability', async ({ page }) => {
    await gotoHydrated(page, '/')

    await expect(page.getByTestId('hero-role')).toContainText('Senior Full-Stack Engineer · London · Open to work')
    await expect(page.getByText('Ask AI about my work').first()).toBeVisible()
  })

  test('sends a typed question to AI search', async ({ page }) => {
    await page.route('**/vertex/query', (route) => route.fulfill({ json: { answer: 'Mocked answer', citations: [] } }))
    await gotoHydrated(page, '/')

    await page.getByTestId('hero-ai-input').fill('What has Joe built with Vue?')
    await page.getByTestId('hero-ai-submit').click()

    await expect(page).toHaveURL(/\/search\?q=/)
    expect(new URL(page.url()).searchParams.get('q')).toBe('What has Joe built with Vue?')
    await expect(page.getByTestId('ai-search-question')).toHaveText('What has Joe built with Vue?')
  })

  test('sends a suggested prompt to AI search', async ({ page }) => {
    await page.route('**/vertex/query', (route) => route.fulfill({ json: { answer: 'Mocked answer', citations: [] } }))
    await gotoHydrated(page, '/')

    const prompt = page.getByTestId('hero-suggested-prompt').first()
    const text = (await prompt.textContent())?.trim() ?? ''
    await prompt.click()

    await expect(page).toHaveURL(/\/search\?q=/)
    await expect(page.getByTestId('ai-search-question')).toHaveText(text)
  })

  test('links the "This site" card to the case study and the source', async ({ page }) => {
    await gotoHydrated(page, '/')

    await expect(page.getByTestId('this-site-case-study-link')).toHaveAttribute('href', '/projects/portfolio')
    await expect(page.getByTestId('this-site-source-link')).toHaveAttribute('href', 'https://github.com/josephpickering9/portfolio')
    await expect(page.getByTestId('footer-source-link')).toHaveAttribute('href', 'https://github.com/josephpickering9/portfolio')
  })

  test('shows visible references in order and hides hidden ones', async ({ page }) => {
    await gotoHydrated(page, '/')

    const cards = page.getByTestId('references-section').getByTestId('reference-card')
    await expect(cards).toHaveCount(2)
    await expect(cards.first()).toContainText('Alex Example')
    await expect(cards.first()).toContainText('Engineering Manager, Acme Studio')
    await expect(cards.nth(1)).toContainText('Sam Sample')
    await expect(page.getByText('Hidden Person')).toHaveCount(0)
  })

  test('links a referee to their LinkedIn profile safely', async ({ page }) => {
    await gotoHydrated(page, '/')

    const link = page.getByTestId('references-section').getByRole('link', { name: 'Alex Example' })
    await expect(link).toHaveAttribute('href', 'https://www.linkedin.com/in/alex-example')
    await expect(link).toHaveAttribute('rel', 'noopener noreferrer')
    await expect(page.getByTestId('references-section').getByRole('link', { name: 'Sam Sample' })).toHaveCount(0)
  })
})
