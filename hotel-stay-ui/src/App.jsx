import { useCallback, useEffect, useState } from 'react'
import SearchForm from './components/SearchForm.jsx'
import ResultsList from './components/ResultsList.jsx'
import ReservationForm from './components/ReservationForm.jsx'
import ConfirmationView from './components/ConfirmationView.jsx'
import { ApiError, getDestinations, reserve as reserveOffer, searchHotels } from './api/hotelApi.js'

// View states: search -> searching -> results | empty | error -> reserving -> confirmed
function App() {
  const [view, setView] = useState('search')
  const [destinations, setDestinations] = useState({ domestic: [], international: [] })
  const [searchCriteria, setSearchCriteria] = useState(null)
  const [offers, setOffers] = useState([])
  const [selectedOffer, setSelectedOffer] = useState(null)
  const [reservation, setReservation] = useState(null)
  const [searchError, setSearchError] = useState('')
  const [reserveError, setReserveError] = useState('')

  useEffect(() => {
    getDestinations()
      .then(setDestinations)
      .catch(() => {
        // Non-fatal: SearchForm falls back to a free-text destination input.
      })
  }, [])

  const handleSearch = useCallback(async (criteria) => {
    setSearchCriteria(criteria)
    setView('searching')
    setSearchError('')
    try {
      const results = await searchHotels(criteria)
      setOffers(results)
      setView(results.length === 0 ? 'empty' : 'results')
    } catch (err) {
      setSearchError(err instanceof ApiError ? err.message : 'Search failed. Please try again.')
      setView('error')
    }
  }, [])

  const handleSelectOffer = useCallback((offer) => {
    setSelectedOffer(offer)
    setReserveError('')
    setView('reserving')
  }, [])

  const handleReserve = useCallback(
    async (guestDetails) => {
      if (!selectedOffer || !searchCriteria) return
      setReserveError('')
      try {
        const created = await reserveOffer({
          offerId: selectedOffer.offerId,
          providerName: selectedOffer.providerName,
          destination: searchCriteria.destination,
          checkIn: searchCriteria.checkIn,
          checkOut: searchCriteria.checkOut,
          roomType: selectedOffer.roomType,
          totalPrice: selectedOffer.totalPrice,
          cancellationPolicy: selectedOffer.cancellationPolicy,
          ...guestDetails,
        })
        setReservation(created)
        setView('confirmed')
      } catch (err) {
        setReserveError(err instanceof ApiError ? err.message : 'Reservation failed. Please try again.')
      }
    },
    [selectedOffer, searchCriteria],
  )

  const handleBackToResults = useCallback(() => {
    setView(offers.length === 0 ? 'empty' : 'results')
    setSelectedOffer(null)
    setReserveError('')
  }, [offers])

  const handleNewSearch = useCallback(() => {
    setView('search')
    setOffers([])
    setSelectedOffer(null)
    setReservation(null)
    setSearchError('')
    setReserveError('')
  }, [])

  return (
    <div className="flex min-h-svh flex-col bg-slate-50 dark:bg-slate-900">
      <header className="px-5 py-8 text-center">
        <h1 className="text-3xl font-bold tracking-tight text-slate-900 dark:text-white">SkyRoute</h1>
        <p className="mt-1 text-slate-500 dark:text-slate-400">Hotel Stay Availability</p>
      </header>

      <main className="flex flex-1 flex-col items-center gap-6 px-5 pb-12">
        {(view === 'search' || view === 'searching' || view === 'error') && (
          <>
            <SearchForm destinations={destinations} onSearch={handleSearch} submitting={view === 'searching'} />
            {view === 'error' && (
              <p
                role="alert"
                className="w-full max-w-md rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700 dark:border-red-900 dark:bg-red-950 dark:text-red-300"
              >
                {searchError}
              </p>
            )}
          </>
        )}

        {view === 'empty' && (
          <div className="flex flex-col items-center gap-4 py-16 text-center">
            <p className="text-slate-500 dark:text-slate-400">No rooms available for these dates.</p>
            <button
              type="button"
              onClick={handleNewSearch}
              className="rounded-lg border border-slate-300 bg-white px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50 dark:border-slate-700 dark:bg-slate-800 dark:text-slate-200 dark:hover:bg-slate-700"
            >
              New search
            </button>
          </div>
        )}

        {view === 'results' && (
          <ResultsList offers={offers} onSelect={handleSelectOffer} onNewSearch={handleNewSearch} />
        )}

        {view === 'reserving' && selectedOffer && (
          <ReservationForm
            offer={selectedOffer}
            destination={searchCriteria?.destination}
            isInternational={destinations.international.includes(searchCriteria?.destination)}
            onSubmit={handleReserve}
            onBack={handleBackToResults}
            errorMessage={reserveError}
          />
        )}

        {view === 'confirmed' && reservation && (
          <ConfirmationView reservation={reservation} onNewSearch={handleNewSearch} />
        )}
      </main>
    </div>
  )
}

export default App
