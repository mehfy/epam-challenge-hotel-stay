import { useState } from 'react'
import { inputClass, labelClass, primaryButtonClass } from '../utils/ui.js'

const ROOM_TYPES = ['Standard', 'Deluxe', 'Suite']

function SearchForm({ destinations, onSearch, submitting }) {
  const [destination, setDestination] = useState('')
  const [checkIn, setCheckIn] = useState('')
  const [checkOut, setCheckOut] = useState('')
  const [roomType, setRoomType] = useState('')
  const [validationError, setValidationError] = useState('')

  const hasDestinations = destinations.domestic.length > 0 || destinations.international.length > 0

  const handleSubmit = (event) => {
    event.preventDefault()

    if (!destination || !checkIn || !checkOut) {
      setValidationError('Destination, check-in, and check-out are required.')
      return
    }
    if (checkOut <= checkIn) {
      setValidationError('Check-out must be after check-in.')
      return
    }

    setValidationError('')
    onSearch({ destination, checkIn, checkOut, roomType: roomType || undefined })
  }

  return (
    <form
      onSubmit={handleSubmit}
      className="flex w-full max-w-md flex-col gap-4 rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-slate-700 dark:bg-slate-800"
    >
      <div className="flex flex-col gap-1.5">
        <label htmlFor="destination" className={labelClass}>
          Destination
        </label>
        {hasDestinations ? (
          <select
            id="destination"
            value={destination}
            onChange={(e) => setDestination(e.target.value)}
            className={inputClass}
          >
            <option value="" disabled>
              Select a destination
            </option>
            {destinations.domestic.length > 0 && (
              <optgroup label="Domestic">
                {destinations.domestic.map((city) => (
                  <option key={city} value={city}>
                    {city}
                  </option>
                ))}
              </optgroup>
            )}
            {destinations.international.length > 0 && (
              <optgroup label="International">
                {destinations.international.map((city) => (
                  <option key={city} value={city}>
                    {city}
                  </option>
                ))}
              </optgroup>
            )}
          </select>
        ) : (
          <input
            id="destination"
            type="text"
            value={destination}
            onChange={(e) => setDestination(e.target.value)}
            placeholder="e.g. London"
            className={inputClass}
          />
        )}
      </div>

      <div className="grid grid-cols-2 gap-4">
        <div className="flex flex-col gap-1.5">
          <label htmlFor="checkIn" className={labelClass}>
            Check-in
          </label>
          <input
            id="checkIn"
            type="date"
            value={checkIn}
            onChange={(e) => setCheckIn(e.target.value)}
            className={inputClass}
          />
        </div>

        <div className="flex flex-col gap-1.5">
          <label htmlFor="checkOut" className={labelClass}>
            Check-out
          </label>
          <input
            id="checkOut"
            type="date"
            value={checkOut}
            onChange={(e) => setCheckOut(e.target.value)}
            className={inputClass}
          />
        </div>
      </div>

      <div className="flex flex-col gap-1.5">
        <label htmlFor="roomType" className={labelClass}>
          Room type
        </label>
        <select id="roomType" value={roomType} onChange={(e) => setRoomType(e.target.value)} className={inputClass}>
          <option value="">Any</option>
          {ROOM_TYPES.map((type) => (
            <option key={type} value={type}>
              {type}
            </option>
          ))}
        </select>
      </div>

      {validationError && (
        <p role="alert" className="text-sm text-red-600 dark:text-red-400">
          {validationError}
        </p>
      )}

      <button type="submit" disabled={submitting} className={primaryButtonClass}>
        {submitting ? 'Searching…' : 'Search'}
      </button>
    </form>
  )
}

export default SearchForm
