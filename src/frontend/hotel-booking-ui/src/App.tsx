import { NavLink, Navigate, Route, Routes } from 'react-router-dom'
import Hotels from './pages/Hotels'
import Rooms from './pages/Rooms'
import Search from './pages/Search'

const navLinkClass = ({ isActive }: { isActive: boolean }) =>
  `px-4 py-2 rounded-lg text-sm font-medium transition-colors ${
    isActive
      ? 'bg-blue-600 text-white'
      : 'text-gray-600 hover:text-blue-600 hover:bg-blue-50'
  }`

function App() {
  return (
    <div className="min-h-screen bg-gray-50">
      {/* Navbar */}
      <nav className="bg-white shadow-sm sticky top-0 z-50">
        <div className="max-w-6xl mx-auto px-4 py-3 flex items-center justify-between">
          <span className="text-xl font-bold text-blue-600 tracking-tight">
            🏨 HotelBooking
          </span>
          <div className="flex gap-1">
            <NavLink to="/hotels" className={navLinkClass}>Hotels</NavLink>
            <NavLink to="/rooms" className={navLinkClass}>Rooms</NavLink>
            <NavLink to="/search" className={navLinkClass}>Search</NavLink>
          </div>
        </div>
      </nav>

      {/* Page content */}
      <main>
        <Routes>
          <Route path="/" element={<Navigate to="/hotels" replace />} />
          <Route path="/hotels" element={<Hotels />} />
          <Route path="/rooms" element={<Rooms />} />
          <Route path="/search" element={<Search />} />
        </Routes>
      </main>
    </div>
  )
}

export default App
