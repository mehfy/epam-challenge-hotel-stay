const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5244'

export class ApiError extends Error {
  constructor(status, body) {
    super(body?.message ?? `Request failed with status ${status}`)
    this.name = 'ApiError'
    this.status = status
    this.error = body?.error ?? 'Error'
    this.details = body?.details ?? null
  }
}

async function request(path, options) {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: { 'Content-Type': 'application/json', ...options?.headers },
    ...options,
  })

  const isJson = response.headers.get('content-type')?.includes('application/json')
  const body = isJson ? await response.json() : null

  if (!response.ok) {
    throw new ApiError(response.status, body)
  }

  return body
}

export function searchHotels({ destination, checkIn, checkOut, roomType }) {
  const params = new URLSearchParams({ destination, checkIn, checkOut })
  if (roomType) params.set('roomType', roomType)
  return request(`/hotels/search?${params.toString()}`)
}

export function reserve(payload) {
  return request('/hotels/reserve', { method: 'POST', body: JSON.stringify(payload) })
}

export function getReservation(reference) {
  return request(`/hotels/reservation/${encodeURIComponent(reference)}`)
}

export function getDestinations() {
  return request('/hotels/destinations')
}
