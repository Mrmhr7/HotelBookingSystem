import React, { useCallback, useEffect, useState } from 'react'
import HotelCard from '../components/HotelCard'
import HotelForm from '../components/HotelForm'
import { hotelService, type Hotel, type HotelDto } from '../services/hotelService'

const Hotels: React.FC = () => {
  const [hotels, setHotels] = useState<Hotel[]>([])
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [showForm, setShowForm] = useState(false)
  const [editTarget, setEditTarget] = useState<Hotel | null>(null)

  const fetchHotels = useCallback(async () => {
    try {
      setLoading(true)
      setError(null)
      const data = await hotelService.getAll()
      setHotels(data)
    } catch (e) {
      setError((e as Error).message)
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => { fetchHotels() }, [fetchHotels])

  const handleSubmit = async (dto: HotelDto) => {
    setSaving(true)
    setError(null)
    try {
      if (editTarget) {
        await hotelService.update(editTarget.hotelId, dto)
      } else {
        await hotelService.create(dto)
      }
      setShowForm(false)
      setEditTarget(null)
      await fetchHotels()
    } catch (e) {
      setError((e as Error).message)
    } finally {
      setSaving(false)
    }
  }

  const handleEdit = (hotel: Hotel) => {
    setEditTarget(hotel)
    setShowForm(true)
  }

  const handleDelete = async (id: number) => {
    if (!window.confirm('Delete this hotel? All its rooms will also be removed.')) return
    try {
      await hotelService.delete(id)
      await fetchHotels()
    } catch (e) {
      setError((e as Error).message)
    }
  }

  const handleCancel = () => {
    setShowForm(false)
    setEditTarget(null)
    setError(null)
  }

  return (
    <div className="max-w-6xl mx-auto px-4 py-8">
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-3xl font-bold text-gray-800">Hotels</h1>
        {!showForm && (
          <button
            onClick={() => { setEditTarget(null); setShowForm(true) }}
            className="py-2 px-5 bg-blue-600 text-white rounded-lg font-medium text-sm hover:bg-blue-700 transition-colors"
          >
            + Add Hotel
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
            {editTarget ? 'Edit Hotel' : 'Add New Hotel'}
          </h2>
          <HotelForm
            initial={editTarget}
            onSubmit={handleSubmit}
            onCancel={handleCancel}
            loading={saving}
          />
        </div>
      )}

      {loading ? (
        <div className="text-center py-12 text-gray-500">Loading hotels…</div>
      ) : hotels.length === 0 ? (
        <div className="text-center py-12 text-gray-400">
          No hotels found. Add your first hotel above.
        </div>
      ) : (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
          {hotels.map((hotel) => (
            <HotelCard
              key={hotel.hotelId}
              hotel={hotel}
              onEdit={handleEdit}
              onDelete={handleDelete}
            />
          ))}
        </div>
      )}
    </div>
  )
}

export default Hotels
