import React from 'react'
import type { Hotel } from '../services/hotelService'

interface Props {
  hotel: Hotel
  onEdit: (hotel: Hotel) => void
  onDelete: (id: number) => void
}

const HotelCard: React.FC<Props> = ({ hotel, onEdit, onDelete }) => {
  return (
    <div className="bg-white rounded-2xl shadow-md overflow-hidden flex flex-col">
      <img
        src={hotel.image}
        alt={hotel.hotelName}
        className="w-full h-48 object-cover"
        onError={(e) => {
          (e.target as HTMLImageElement).src =
            'https://placehold.co/800x400?text=No+Image'
        }}
      />
      <div className="p-4 flex flex-col flex-1">
        <h3 className="text-xl font-semibold text-gray-800">{hotel.hotelName}</h3>
        <p className="text-sm text-gray-500 mt-1 flex-1">{hotel.address}</p>
        <div className="flex gap-2 mt-4">
          <button
            onClick={() => onEdit(hotel)}
            className="flex-1 py-2 px-4 bg-blue-600 text-white rounded-lg text-sm font-medium hover:bg-blue-700 transition-colors"
          >
            Edit
          </button>
          <button
            onClick={() => onDelete(hotel.hotelId)}
            className="flex-1 py-2 px-4 bg-red-500 text-white rounded-lg text-sm font-medium hover:bg-red-600 transition-colors"
          >
            Delete
          </button>
        </div>
      </div>
    </div>
  )
}

export default HotelCard
