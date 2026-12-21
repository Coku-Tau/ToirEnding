import axios from 'axios'

export const http = axios.create({ baseURL: '/api' }) as CustomAxiosInstance

http.interceptors.response.use(
    (res) => res.data,
    (err) => {
        const status = err.response?.status
        const payload = err.response?.data
        console.error('[API Error]', { status, url: err.config?.url, payload })
        
        const msgs: Record<number, string> = {
            400: 'Ошибка валидации данных',
            403: 'Недостаточно прав',
            404: 'Объект не найден',
            409: 'Конфликт данных',
            429: 'Слишком много запросов',
            500: 'Внутренняя ошибка сервера. Повторите позже'
        }

        const message = payload?.message || msgs[status] || 'Ошибка соединения с сервером'
        window.dispatchEvent(new CustomEvent('app-toast', { detail: { text: message, color: 'error' } }))
        return Promise.reject({ ...payload, status, message })
    }
)