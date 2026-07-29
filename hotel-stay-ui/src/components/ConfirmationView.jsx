import { formatCancellationPolicy, formatCurrency } from '../utils/format.js'
import { primaryButtonClass } from '../utils/ui.js'

function ConfirmationView({ reservation, onNewSearch }) {
  return (
    <div className="w-full max-w-md rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-slate-700 dark:bg-slate-800">
      <div className="mb-5 flex flex-col items-center text-center">
        <span className="mb-2 flex h-12 w-12 items-center justify-center rounded-full bg-emerald-100 text-2xl text-emerald-600 dark:bg-emerald-500/20 dark:text-emerald-400">
          ✓
        </span>
        <h2 className="text-lg font-semibold text-slate-900 dark:text-white">Reservation confirmed</h2>
        <p className="mt-1 font-mono text-2xl font-bold text-violet-600 dark:text-violet-400">
          {reservation.referenceNumber}
        </p>
      </div>

      <dl className="mb-6 flex flex-col gap-2">
        {[
          ['Provider', reservation.providerName],
          ['Destination', reservation.destination],
          ['Room type', reservation.roomType],
          ['Check-in', reservation.checkIn],
          ['Check-out', reservation.checkOut],
          ['Total price', formatCurrency(reservation.totalPrice)],
          ['Cancellation policy', formatCancellationPolicy(reservation.cancellationPolicy)],
        ].map(([label, value]) => (
          <div
            key={label}
            className="flex justify-between gap-2 border-b border-slate-100 pb-2 text-sm last:border-0 dark:border-slate-700"
          >
            <dt className="text-slate-500 dark:text-slate-400">{label}</dt>
            <dd className="text-right font-semibold text-slate-900 dark:text-slate-100">{value}</dd>
          </div>
        ))}
      </dl>

      <button type="button" onClick={onNewSearch} className={`${primaryButtonClass} w-full`}>
        Book another stay
      </button>
    </div>
  )
}

export default ConfirmationView
