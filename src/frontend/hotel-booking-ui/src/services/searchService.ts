import apiClient from './apiClient'

export interface AvailableRoom {
  roomId: number
  roomTitle: string
  rentPerDay: number
  numberOfDays: number
  totalCost: number
}

export interface SearchResult {
  hotelId: number
  hotelName: string
  address: string
  image: string
  availableRooms: AvailableRoom[]
}

interface ApiResponse<T> {
  success: boolean
  message: string
  data: T
}

export const searchService = {
  search: async (fromDate: string, toDate: string): Promise<SearchResult[]> => {
    const res = await apiClient.get<ApiResponse<SearchResult[]>>('/search', {
      params: { fromDate, toDate },
    })
    return res.data.data
  },
}
