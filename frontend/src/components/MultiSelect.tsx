import { useState, useMemo } from 'react'

interface Option {
  id: number
  label: string
}

interface MultiSelectProps {
  options: Option[]
  value: number[]
  onChange: (ids: number[]) => void
  placeholder?: string
  searchPlaceholder?: string
}

export default function MultiSelect({
  options,
  value,
  onChange,
  placeholder = 'Select...',
  searchPlaceholder = 'Search...',
}: MultiSelectProps) {
  const [open, setOpen] = useState(false)
  const [query, setQuery] = useState('')

  const filtered = useMemo(() => {
    if (!query) return options
    const q = query.toLowerCase()
    return options.filter((o) => o.label.toLowerCase().includes(q))
  }, [options, query])

  const selectedLabels = options.filter((o) => value.includes(o.id)).map((o) => o.label)

  const toggle = (id: number) => {
    if (value.includes(id)) onChange(value.filter((v) => v !== id))
    else onChange([...value, id])
  }

  return (
    <div className="relative">
      <button
        type="button"
        onClick={() => setOpen(!open)}
        className="flex min-h-[40px] w-full items-center justify-between rounded-lg border border-slate-200 bg-white px-4 py-2 text-left text-sm focus:border-primary-500 focus:outline-none focus:ring-1 focus:ring-primary-500 dark:border-neutral-700 dark:bg-neutral-800 dark:text-white"
      >
        <span className={selectedLabels.length ? 'text-slate-800 dark:text-white' : 'text-slate-400 dark:text-neutral-500'}>
          {selectedLabels.length ? selectedLabels.join(', ') : placeholder}
        </span>
        <span className="text-slate-400">▼</span>
      </button>
      {open && (
        <>
          <div className="fixed inset-0 z-10" onClick={() => setOpen(false)} />
          <div className="absolute top-full left-0 right-0 z-20 mt-1 max-h-60 overflow-auto rounded-lg border border-slate-200 bg-white shadow-lg dark:border-neutral-700 dark:bg-neutral-900">
            <input
              type="text"
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              placeholder={searchPlaceholder}
              className="w-full border-b border-slate-100 px-4 py-2 text-sm focus:outline-none dark:border-neutral-700 dark:bg-neutral-800 dark:text-white"
            />
            {filtered.map((opt) => (
              <label
                key={opt.id}
                className="flex cursor-pointer items-center gap-2 px-4 py-2 hover:bg-slate-50 dark:hover:bg-neutral-800"
              >
                <input
                  type="checkbox"
                  checked={value.includes(opt.id)}
                  onChange={() => toggle(opt.id)}
                  className="rounded border-slate-300 text-primary-600 focus:ring-primary-500"
                />
                <span className="text-sm dark:text-neutral-200">{opt.label}</span>
              </label>
            ))}
          </div>
        </>
      )}
    </div>
  )
}
