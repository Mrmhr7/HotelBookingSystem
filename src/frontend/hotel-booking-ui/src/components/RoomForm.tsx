import React, { useEffect, useState } from 'react'
import type { Hotel } from '../services/hotelService'
import type { Room, RoomDto } from '../services/roomService'

interface Props {
  initial?: Room | null
  hotels: Hotel[]
  onSubmit: (dto: RoomDto) => Promise<void>
  onCancel: () => void
  loading: boolean
}

const toInputDate = (iso: string) => iso.split('T')[0]

const RoomForm: React.FC<Props> = ({ initial, hotels, onSubmit, onCancel, loading }) => {
  const [form, setForm] = useState<RoomDto>({
    hotelId: hotels[0]?.hotelId ?? 0,
    roomTitle: '',
    fromDate: '',
    toDate: '',
    rentPerDay: 0,
  })
  const [errors, setErrors] = useState<Record<string, string>>({})

  useEffect(() => {
    if (initial) {
      setForm({
        hotelId: initial.hotelId,
        roomTitle: initial.roomTitle,
        fromDate: toInputDate(initial.fromDate),
        toDate: toInputDate(initial.toDate),
        rentPerDay: initial.rentPerDay,
      })
    }
  }, [initial])

  const validate = (): boolean => {
    const errs: Record<string, string> = {}
    if (!form.hotelId) errs.hotelId = 'Please select a hotel.'
    if (!form.roomTitle.trim()) errs.roomTitle = 'Room title is required.'
    if (!form.fromDate) errs.fromDate = 'From date is required.'
    if (!form.toDate) errs.toDate = 'To date is required.'
    if (form.fromDate && form.toDate && form.toDate <= form.fromDate)
      errs.toDate = 'To date must be after From date.'
    if (!form.rentPerDay || form.rentPerDay <= 0)
      errs.rentPerDay = 'Rent per day must be greater than 0.'
    setErrors(errs)
    return Object.keys(errs).length === 0
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!validate()) return
    await onSubmit({
      ...form,
      fromDate: new Date(form.fromDate).toISOString(),
      toDate: new Date(form.toDate).toISOString(),
    })
  }

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-4" noValidate>
      <div>
        <label className="block text-sm font-medium text-gray-700 mb-1">
          Hotel <span className="text-red-500">*</span>
        </label>
        <select
          value={form.hotelId}
          onChange={(e) => setForm({ ...form, hotelId: Number(e.target.value) })}
          className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 bg-white"
        >
          <option value={0} disabled>Select a hotel</option>
          {hotels.map((h) => (
            <option key={h.hotelId} value={h.hotelId}>{h.hotelName}</option>
          ))}
        </select>
        {errors.hotelId && <p className="text-red-500 text-xs mt-1">{errors.hotelId}</p>}
      </div>

      <div>
        <label className="block text-sm font-medium text-gray-700 mb-1">
          Room Title <span className="text-red-500">*</span>
        </label>
        <input
          type="text"
          value={form.roomTitle}
          onChange={(e) => setForm({ ...form, roomTitle: e.target.value })}
          className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          placeholder="e.g. Ocean View Suite"
        />
        {errors.roomTitle && <p className="text-red-500 text-xs mt-1">{errors.roomTitle}</p>}
      </div>

      <div className="grid grid-cols-2 gap-3">
        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            From Date <span className="text-red-500">*</span>
          </label>
          <input
            type="date"
            value={form.fromDate}
            onChange={(e) => setForm({ ...form, fromDate: e.target.value })}
            className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
          {errors.fromDate && <p className="text-red-500 text-xs mt-1">{errors.fromDate}</p>}
        </div>
        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            To Date <span className="text-red-500">*</span>
          </label>
          <input
            type="date"
            value={form.toDate}
            min={form.fromDate}
            onChange={(e) => setForm({ ...form, toDate: e.target.value })}
            className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
          {errors.toDate && <p className="text-red-500 text-xs mt-1">{errors.toDate}</p>}
        </div>
      </div>

      <div>
        <label className="block text-sm font-medium text-gray-700 mb-1">
          Rent Per Day ($) <span className="text-red-500">*</span>
        </label>
        <input
          type="number"
          min={1}
          step={0.01}
          value={form.rentPerDay || ''}
          onChange={(e) => setForm({ ...form, rentPerDay: parseFloat(e.target.value) || 0 })}
          className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          placeholder="e.g. 150"
        />
        {errors.rentPerDay && <p className="text-red-500 text-xs mt-1">{errors.rentPerDay}</p>}
      </div>

      <div className="flex gap-3 pt-2">
        <button
          type="submit"
          disabled={loading}
          className="flex-1 py-2 bg-blue-600 text-white rounded-lg font-medium text-sm hover:bg-blue-700 disabled:opacity-60 transition-colors"
        >
          {loading ? 'Saving…' : initial ? 'Update Room' : 'Add Room'}
        </button>
        <button
          type="button"
          onClick={onCancel}
          className="flex-1 py-2 bg-gray-200 text-gray-700 rounded-lg font-medium text-sm hover:bg-gray-300 transition-colors"
        >
          Cancel
        </button>
      </div>
    </form>
  )
}

export default RoomForm
