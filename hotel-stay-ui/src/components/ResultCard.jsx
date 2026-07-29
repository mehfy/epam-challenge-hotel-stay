import { formatCancellationPolicy, formatCurrency } from '../utils/format.js'

function ResultCard({ offer, onSelect }) {
  return (
    <article className="flex h-full flex-col gap-3 rounded-xl border border-slate-200 bg-white p-4 shadow-sm transition hover:shadow-md dark:border-slate-700 dark:bg-slate-800">
      <div className="flex items-center justify-between">
        <span className="inline-flex items-center rounded-full bg-violet-100 px-2.5 py-0.5 text-xs font-semibold text-violet-700 dark:bg-violet-500/20 dark:text-violet-300">
          {offer.providerName}
        </span>
        <span className="font-semibold text-slate-900 dark:text-white">{offer.roomType}</span>
      </div>

      <dl className="flex flex-col gap-1.5 text-sm">
        <div className="flex justify-between gap-2">
          <dt className="text-slate-500 dark:text-slate-400">Per night</dt>
          <dd className="text-slate-900 dark:text-slate-100">{formatCurrency(offer.perNightRate)}</dd>
        </div>
        <div className="flex justify-between gap-2">
          <dt className="text-slate-500 dark:text-slate-400">Total price</dt>
          <dd className="font-bold text-slate-900 dark:text-white">{formatCurrency(offer.totalPrice)}</dd>
        </div>
        <div className="flex justify-between gap-2">
          <dt className="text-slate-500 dark:text-slate-400">Cancellation</dt>
          <dd className="text-right text-slate-900 dark:text-slate-100">
            {formatCancellationPolicy(offer.cancellationPolicy)}
          </dd>
        </div>
        {offer.starRating != null && (
          <div className="flex justify-between gap-2">
            <dt className="text-slate-500 dark:text-slate-400">Star rating</dt>
            <dd className="text-amber-500">{'★'.repeat(offer.starRating)}</dd>
          </div>
        )}
      </dl>

      {offer.amenities?.length > 0 && (
        <ul className="flex flex-wrap gap-1.5">
          {offer.amenities.map((amenity) => (
            <li
              key={amenity}
              className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs text-slate-600 dark:bg-slate-700 dark:text-slate-300"
            >
              {amenity}
            </li>
          ))}
        </ul>
      )}

      <button
        type="button"
        onClick={onSelect}
        className="mt-auto rounded-lg bg-violet-600 py-2.5 text-sm font-semibold text-white transition hover:bg-violet-700"
      >
        Select
      </button>
    </article>
  )
}

export default ResultCard
