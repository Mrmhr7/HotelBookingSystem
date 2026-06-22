import React from 'react'
import type { SearchResult } from '../services/searchService'

interface Props {
  result: SearchResult
}

const SearchResultCard: React.FC<Props> = ({ result }) => {
  return (
    <div className="bg-white rounded-2xl shadow-md overflow-hidden">
      <img
        src={result.image}
        alt={result.hotelName}
        className="w-full h-40 object-cover"
        onError={(e) => {
          (e.target as HTMLImageElement).src =
            'https://placehold.co/800x400?text=No+Image'
        }}
      />
      <div className="p-5">
        <h3 className="text-xl font-semibold text-gray-800">{result.hotelName}</h3>
        <p className="text-sm text-gray-500 mt-1 mb-4">{result.address}</p>

        <h4 className="text-sm font-semibold text-gray-600 uppercase tracking-wide mb-2">
          Available Rooms
        </h4>
        <div className="flex flex-col gap-3">
          {result.availableRooms.map((room) => (
            <div
              key={room.roomId}
              className="flex items-center justify-between bg-gray-50 rounded-xl px-4 py-3"
            >
              <div>
                <p className="font-medium text-gray-800">{room.roomTitle}</p>
                <p className="text-xs text-gray-500">
                  ${room.rentPerDay}/day × {room.numberOfDays} day
                  {room.numberOfDays !== 1 ? 's' : ''}
                </p>
              </div>
              <span className="text-blue-600 font-bold text-base">
                ${room.totalCost.toFixed(2)}
              </span>
            </div>
          ))}
        </div>
      </div>
    </div>
  )
}

export default SearchResultCard
