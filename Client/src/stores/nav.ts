import { defineStore } from 'pinia'

export interface NavItem {
  label: string
  icon: string
  route: string
}

export const useNavStore = defineStore('nav', {
  state: () => ({
    items: [
      { label: 'Home', icon: 'pi pi-home', route: '/' },
      { label: 'About', icon: 'pi pi-user', route: '/about' },
      { label: 'Projects', icon: 'pi pi-code', route: '/projects' },
      { label: 'Contact', icon: 'pi pi-envelope', route: '/contact' },
    ] as NavItem[],
  }),
})
