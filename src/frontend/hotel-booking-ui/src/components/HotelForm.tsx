import React, { useEffect, useState } from 'react'
import type { Hotel, HotelDto } from '../services/hotelService'

interface Props {
  initial?: Hotel | null
  onSubmit: (dto: HotelDto) => Promise<void>
  onCancel: () => void
  loading: boolean
}

const HotelForm: React.FC<Props> = ({ initial, onSubmit, onCancel, loading }) => {
  const [form, setForm] = useState<HotelDto>({
    hotelName: '',
    address: '',
    image: '',
  })
  const [errors, setErrors] = useState<Partial<HotelDto>>({})

  useEffect(() => {
    if (initial) {
      setForm({
        hotelName: initial.hotelName,
        address: initial.address,
        image: initial.image,
      })
    }
  }, [initial])

  const validate = (): boolean => {
    const errs: Partial<HotelDto> = {}
    if (!form.hotelName.trim()) errs.hotelName = 'Hotel name is required.'
    if (!form.address.trim()) errs.address = 'Address is required.'
    if (!form.image.trim()) {
      errs.image = 'Image URL is required.'
    } else {
      try { new URL(form.image) } catch { errs.image = 'Must be a valid URL.' }
    }
    setErrors(errs)
    return Object.keys(errs).length === 0
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!validate()) return
    await onSubmit(form)
  }

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-4" noValidate>
      <div>
        <label className="block text-sm font-medium text-gray-700 mb-1">
          Hotel Name <span className="text-red-500">*</span>
        </label>
        <input
          type="text"
          value={form.hotelName}
          onChange={(e) => setForm({ ...form, hotelName: e.target.value })}
          className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          placeholder="e.g. Hotel Paradise"
        />
        {errors.hotelName && <p className="text-red-500 text-xs mt-1">{errors.hotelName}</p>}
      </div>

      <div>
        <label className="block text-sm font-medium text-gray-700 mb-1">
          Address <span className="text-red-500">*</span>
        </label>
        <input
          type="text"
          value={form.address}
          onChange={(e) => setForm({ ...form, address: e.target.value })}
          className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          placeholder="e.g. 123 Ocean Drive, Miami, FL"
        />
        {errors.address && <p className="text-red-500 text-xs mt-1">{errors.address}</p>}
      </div>

      <div>
        <label className="block text-sm font-medium text-gray-700 mb-1">
          Image URL <span className="text-red-500">*</span>
        </label>
        <input
          type="url"
          value={form.image}
          onChange={(e) => setForm({ ...form, image: e.target.value })}
          className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          placeholder="https://..."
        />
        {errors.image && <p className="text-red-500 text-xs mt-1">{errors.image}</p>}
        {form.image && (() => { try { new URL(form.image); return true } catch { return false } })() && (
          <img
            src={form.image}
            alt="Preview"
            className="mt-2 w-full h-32 object-cover rounded-lg"
            onError={(e) => { (e.target as HTMLImageElement).style.display = 'none' }}
          />
        )}
      </div>

      <div className="flex gap-3 pt-2">
        <button
          type="submit"
          disabled={loading}
          className="flex-1 py-2 bg-blue-600 text-white rounded-lg font-medium text-sm hover:bg-blue-700 disabled:opacity-60 transition-colors"
        >
          {loading ? 'Saving…' : initial ? 'Update Hotel' : 'Add Hotel'}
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

export default HotelForm
