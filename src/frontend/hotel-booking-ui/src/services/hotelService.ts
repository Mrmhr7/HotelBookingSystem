import apiClient from './apiClient'

export interface Hotel {
  hotelId: number
  hotelName: string
  address: string
  image: string
}

export interface HotelDto {
  hotelName: string
  address: string
  image: string
}

interface ApiResponse<T> {
  success: boolean
  message: string
  data: T
}

export const hotelService = {
  getAll: async (): Promise<Hotel[]> => {
    const res = await apiClient.get<ApiResponse<Hotel[]>>('/hotel')
    return res.data.data
  },

  getById: async (id: number): Promise<Hotel> => {
    const res = await apiClient.get<ApiResponse<Hotel>>(`/hotel/${id}`)
    return res.data.data
  },

  create: async (dto: HotelDto): Promise<Hotel> => {
    const res = await apiClient.post<ApiResponse<Hotel>>('/hotel', dto)
    return res.data.data
  },

  update: async (id: number, dto: HotelDto): Promise<Hotel> => {
    const res = await apiClient.put<ApiResponse<Hotel>>(`/hotel/${id}`, dto)
    return res.data.data
  },

  delete: async (id: number): Promise<void> => {
    await apiClient.delete(`/hotel/${id}`)
  },
}
