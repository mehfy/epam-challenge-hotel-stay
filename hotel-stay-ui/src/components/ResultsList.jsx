import { useMemo, useState } from 'react'
import ResultCard from './ResultCard.jsx'
import { secondaryButtonClass } from '../utils/ui.js'

function ResultsList({ offers, onSelect, onNewSearch }) {
  const [sortDirection, setSortDirection] = useState('asc')

  const sortedOffers = useMemo(() => {
    const copy = [...offers]
    copy.sort((a, b) => (sortDirection === 'asc' ? a.totalPrice - b.totalPrice : b.totalPrice - a.totalPrice))
    return copy
  }, [offers, sortDirection])

  return (
    <div className="w-full max-w-5xl">
      <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
        <h2 className="text-lg font-semibold text-slate-900 dark:text-white">
          {offers.length} room{offers.length === 1 ? '' : 's'} found
        </h2>
        <div className="flex gap-2">
          <button
            type="button"
            onClick={() => setSortDirection((d) => (d === 'asc' ? 'desc' : 'asc'))}
            className={secondaryButtonClass}
          >
            Total price: {sortDirection === 'asc' ? 'Low to high' : 'High to low'}
          </button>
          <button type="button" onClick={onNewSearch} className={secondaryButtonClass}>
            New search
          </button>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {sortedOffers.map((offer) => (
          <ResultCard key={offer.offerId} offer={offer} onSelect={() => onSelect(offer)} />
        ))}
      </div>
    </div>
  )
}

export default ResultsList
