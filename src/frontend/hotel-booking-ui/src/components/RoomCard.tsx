import React from 'react'
import type { Room } from '../services/roomService'

interface Props {
  room: Room
  onEdit: (room: Room) => void
  onDelete: (id: number) => void
}

const formatDate = (iso: string) =>
  new Date(iso).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
  })

const RoomCard: React.FC<Props> = ({ room, onEdit, onDelete }) => {
  return (
    <div className="bg-white rounded-2xl shadow-md p-5 flex flex-col gap-2">
      <div className="flex items-start justify-between">
        <h3 className="text-lg font-semibold text-gray-800">{room.roomTitle}</h3>
        <span className="text-blue-600 font-bold text-base">${room.rentPerDay}/day</span>
      </div>
      <p className="text-sm text-gray-500">Hotel ID: {room.hotelId}</p>
      <p className="text-sm text-gray-500">
        Available: {formatDate(room.fromDate)} – {formatDate(room.toDate)}
      </p>
      <div className="flex gap-2 mt-2">
        <button
          onClick={() => onEdit(room)}
          className="flex-1 py-2 bg-blue-600 text-white rounded-lg text-sm font-medium hover:bg-blue-700 transition-colors"
        >
          Edit
        </button>
        <button
          onClick={() => onDelete(room.roomId)}
          className="flex-1 py-2 bg-red-500 text-white rounded-lg text-sm font-medium hover:bg-red-600 transition-colors"
        >
          Delete
        </button>
      </div>
    </div>
  )
}

export default RoomCard
