<script setup lang="ts">
import { ref } from 'vue'
import Button from 'primevue/button'
import Drawer from 'primevue/drawer'
import { useNavStore } from '@/stores/nav'
import { useRoute } from 'vue-router'

defineOptions({ name: 'AppNavbar' })

const nav = useNavStore()
const route = useRoute()
const drawerVisible = ref(false)
</script>

<template>
  <header class="px-4 py-2 border-b border-surface-700">
    <Button icon="pi pi-bars" text @click="drawerVisible = true" />
  </header>

  <Drawer v-model:visible="drawerVisible" position="left">
    <template #header>
      <span class="text-base font-semibold">Menu</span>
    </template>

    <nav class="flex flex-col gap-1 py-2">
      <RouterLink
        v-for="item in nav.items"
        :key="item.route"
        :to="item.route"
        class="flex items-center gap-3 px-3.5 py-2.5 rounded-md no-underline text-surface-300 text-base transition-colors duration-150 hover:bg-surface-700 hover:text-surface-0"
        :class="{ 'bg-surface-700 text-primary': route.path === item.route }"
        @click="drawerVisible = false"
      >
        <i :class="[item.icon, 'text-lg w-5 text-center']" />
        <span>{{ item.label }}</span>
      </RouterLink>
    </nav>
  </Drawer>
</template>
