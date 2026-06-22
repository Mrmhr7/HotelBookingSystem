import React, { useState } from 'react'
import SearchResultCard from '../components/SearchResultCard'
import { searchService, type SearchResult } from '../services/searchService'

const Search: React.FC = () => {
  const today = new Date().toISOString().split('T')[0]
  const [fromDate, setFromDate] = useState('')
  const [toDate, setToDate] = useState('')
  const [results, setResults] = useState<SearchResult[]>([])
  const [searched, setSearched] = useState(false)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  const handleSearch = async (e: React.FormEvent) => {
    e.preventDefault()
    setError(null)

    if (!fromDate || !toDate) {
      setError('Both dates are required.')
      return
    }
    if (toDate <= fromDate) {
      setError('Check-out date must be after check-in date.')
      return
    }

    setLoading(true)
    try {
      const data = await searchService.search(fromDate, toDate)
      setResults(data)
      setSearched(true)
    } catch (e) {
      setError((e as Error).message)
    } finally {
      setLoading(false)
    }
  }

  const totalRooms = results.reduce((sum, r) => sum + r.availableRooms.length, 0)

  return (
    <div className="max-w-6xl mx-auto px-4 py-8">
      <h1 className="text-3xl font-bold text-gray-800 mb-2">Find Available Rooms</h1>
      <p className="text-gray-500 mb-6 text-sm">
        Enter your check-in and check-out dates to see available rooms and booking costs.
      </p>

      <form
        onSubmit={handleSearch}
        className="bg-white rounded-2xl shadow-md p-6 mb-8 flex flex-col sm:flex-row gap-4 items-end"
      >
        <div className="flex-1">
          <label className="block text-sm font-medium text-gray-700 mb-1">
            Check-in Date <span className="text-red-500">*</span>
          </label>
          <input
            type="date"
            value={fromDate}
            min={today}
            onChange={(e) => setFromDate(e.target.value)}
            className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
        </div>
        <div className="flex-1">
          <label className="block text-sm font-medium text-gray-700 mb-1">
            Check-out Date <span className="text-red-500">*</span>
          </label>
          <input
            type="date"
            value={toDate}
            min={fromDate || today}
            onChange={(e) => setToDate(e.target.value)}
            className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
        </div>
        <button
          type="submit"
          disabled={loading}
          className="py-2 px-8 bg-blue-600 text-white rounded-lg font-medium text-sm hover:bg-blue-700 disabled:opacity-60 transition-colors whitespace-nowrap"
        >
          {loading ? 'Searching…' : 'Search'}
        </button>
      </form>

      {error && (
        <div className="mb-6 p-3 bg-red-50 border border-red-200 text-red-700 rounded-lg text-sm">
          {error}
        </div>
      )}

      {searched && (
        <div className="mb-4 text-sm text-gray-600">
          {results.length === 0
            ? 'No available rooms found for the selected dates.'
            : `Found ${totalRooms} available room${totalRooms !== 1 ? 's' : ''} across ${results.length} hotel${results.length !== 1 ? 's' : ''}.`}
        </div>
      )}

      {results.length > 0 && (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          {results.map((result) => (
            <SearchResultCard key={result.hotelId} result={result} />
          ))}
        </div>
      )}
    </div>
  )
}

export default Search
