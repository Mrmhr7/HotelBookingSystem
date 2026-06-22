import React, { useCallback, useEffect, useState } from 'react'
import RoomCard from '../components/RoomCard'
import RoomForm from '../components/RoomForm'
import { hotelService, type Hotel } from '../services/hotelService'
import { roomService, type Room, type RoomDto } from '../services/roomService'

const Rooms: React.FC = () => {
  const [rooms, setRooms] = useState<Room[]>([])
  const [hotels, setHotels] = useState<Hotel[]>([])
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [showForm, setShowForm] = useState(false)
  const [editTarget, setEditTarget] = useState<Room | null>(null)
  const [filterHotelId, setFilterHotelId] = useState<number>(0)

  const fetchAll = useCallback(async () => {
    try {
      setLoading(true)
      setError(null)
      const [roomData, hotelData] = await Promise.all([
        roomService.getAll(),
        hotelService.getAll(),
      ])
      setRooms(roomData)
      setHotels(hotelData)
    } catch (e) {
      setError((e as Error).message)
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => { fetchAll() }, [fetchAll])

  const handleSubmit = async (dto: RoomDto) => {
    setSaving(true)
    setError(null)
    try {
      if (editTarget) {
        await roomService.update(editTarget.roomId, dto)
      } else {
        await roomService.create(dto)
      }
      setShowForm(false)
      setEditTarget(null)
      await fetchAll()
    } catch (e) {
      setError((e as Error).message)
    } finally {
      setSaving(false)
    }
  }

  const handleEdit = (room: Room) => {
    setEditTarget(room)
    setShowForm(true)
  }

  const handleDelete = async (id: number) => {
    if (!window.confirm('Delete this room?')) return
    try {
      await roomService.delete(id)
      await fetchAll()
    } catch (e) {
      setError((e as Error).message)
    }
  }

  const handleCancel = () => {
    setShowForm(false)
    setEditTarget(null)
    setError(null)
  }

  const displayedRooms = filterHotelId
    ? rooms.filter((r) => r.hotelId === filterHotelId)
    : rooms

  const hotelName = (id: number) =>
    hotels.find((h) => h.hotelId === id)?.hotelName ?? `Hotel #${id}`

  return (
    <div className="max-w-6xl mx-auto px-4 py-8">
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-3xl font-bold text-gray-800">Rooms</h1>
        {!showForm && (
          <button
            onClick={() => { setEditTarget(null); setShowForm(true) }}
            className="py-2 px-5 bg-blue-600 text-white rounded-lg font-medium text-sm hover:bg-blue-700 transition-colors"
          >
            + Add Room
          </button>
        )}
      </div>

      {error && (
        <div className="mb-4 p-3 bg-red-50 border border-red-200 text-red-700 rounded-lg text-sm">
          {error}
        </div>
      )}

      {showForm && (
        <div className="bg-white rounded-2xl shadow-md p-6 mb-6">
          <h2 className="text-lg font-semibold text-gray-800 mb-4">
            {editTarget ? 'Edit Room' : 'Add New Room'}
          </h2>
          <RoomForm
            initial={editTarget}
            hotels={hotels}
            onSubmit={handleSubmit}
            onCancel={handleCancel}
            loading={saving}
          />
        </div>
      )}

      {!showForm && hotels.length > 0 && (
        <div className="mb-5">
          <label className="text-sm font-medium text-gray-600 mr-2">Filter by hotel:</label>
          <select
            value={filterHotelId}
            onChange={(e) => setFilterHotelId(Number(e.target.value))}
            className="border border-gray-300 rounded-lg px-3 py-1.5 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 bg-white"
          >
            <option value={0}>All Hotels</option>
            {hotels.map((h) => (
              <option key={h.hotelId} value={h.hotelId}>{h.hotelName}</option>
            ))}
          </select>
        </div>
      )}

      {loading ? (
        <div className="text-center py-12 text-gray-500">Loading rooms…</div>
      ) : displayedRooms.length === 0 ? (
        <div className="text-center py-12 text-gray-400">
          No rooms found. Add your first room above.
        </div>
      ) : (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
          {displayedRooms.map((room) => (
            <div key={room.roomId}>
              <p className="text-xs font-semibold text-blue-500 uppercase mb-1 px-1">
                {hotelName(room.hotelId)}
              </p>
              <RoomCard room={room} onEdit={handleEdit} onDelete={handleDelete} />
            </div>
          ))}
        </div>
      )}
    </div>
  )
}

export default Rooms
