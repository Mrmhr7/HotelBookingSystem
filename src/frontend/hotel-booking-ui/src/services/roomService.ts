import apiClient from './apiClient'

export interface Room {
  roomId: number
  hotelId: number
  roomTitle: string
  fromDate: string
  toDate: string
  rentPerDay: number
}

export interface RoomDto {
  hotelId: number
  roomTitle: string
  fromDate: string
  toDate: string
  rentPerDay: number
}

interface ApiResponse<T> {
  success: boolean
  message: string
  data: T
}

export const roomService = {
  getAll: async (): Promise<Room[]> => {
    const res = await apiClient.get<ApiResponse<Room[]>>('/room')
    return res.data.data
  },

  getByHotel: async (hotelId: number): Promise<Room[]> => {
    const res = await apiClient.get<ApiResponse<Room[]>>(`/room/hotel/${hotelId}`)
    return res.data.data
  },

  getById: async (id: number): Promise<Room> => {
    const res = await apiClient.get<ApiResponse<Room>>(`/room/${id}`)
    return res.data.data
  },

  create: async (dto: RoomDto): Promise<Room> => {
    const res = await apiClient.post<ApiResponse<Room>>('/room', dto)
    return res.data.data
  },

  update: async (id: number, dto: RoomDto): Promise<Room> => {
    const res = await apiClient.put<ApiResponse<Room>>(`/room/${id}`, dto)
    return res.data.data
  },

  delete: async (id: number): Promise<void> => {
    await apiClient.delete(`/room/${id}`)
  },
}
