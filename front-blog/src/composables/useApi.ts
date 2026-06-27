import { ref, onMounted, type Ref } from 'vue'

export function useApi<T>(apiFn: () => Promise<T>, fallbackFn?: () => T): {
  data: Ref<T | null>
  loading: Ref<boolean>
  error: Ref<string>
} {
  const data = ref<T | null>(null) as Ref<T | null>
  const loading = ref(true)
  const error = ref('')

  onMounted(async () => {
    try {
      data.value = await apiFn()
    } catch (e: any) {
      if (fallbackFn) {
        data.value = fallbackFn()
      } else {
        error.value = e.message || '加载失败'
      }
    } finally {
      loading.value = false
    }
  })

  return { data, loading, error }
}
