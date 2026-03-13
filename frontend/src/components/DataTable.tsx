import { ReactNode } from 'react'

interface Column<T> {
  key: string
  header: string
  render?: (row: T) => ReactNode
}

interface DataTableProps<T> {
  columns: Column<T>[]
  data: T[]
  keyExtractor: (row: T) => string | number
  actions?: (row: T) => ReactNode
  onSearch?: (q: string) => void
  searchPlaceholder?: string
}

export default function DataTable<T>({
  columns,
  data,
  keyExtractor,
  actions,
  onSearch,
  searchPlaceholder = 'Search...',
}: DataTableProps<T>) {
  return (
    <div className="rounded-xl border border-slate-200 bg-white shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
      {onSearch && (
        <div className="border-b border-slate-200 dark:border-neutral-800 p-4">
          <input
            type="search"
            placeholder={searchPlaceholder}
            onChange={(e) => onSearch(e.target.value)}
            className="w-full max-w-xs rounded-lg border border-slate-200 px-4 py-2 text-sm focus:border-primary-500 focus:outline-none dark:border-neutral-700 dark:bg-neutral-800 dark:text-white"
          />
        </div>
      )}
      <div className="overflow-x-auto">
        <table className="w-full">
          <thead>
            <tr className="border-b border-slate-200 bg-slate-50 dark:border-neutral-700 dark:bg-neutral-800">
              {columns.map((col) => (
                <th key={col.key} className="px-4 py-3 text-left text-sm font-medium text-slate-600 dark:text-neutral-300">
                  {col.header}
                </th>
              ))}
              {actions && <th className="px-4 py-3 text-right text-sm font-medium text-slate-600 dark:text-neutral-300">Actions</th>}
            </tr>
          </thead>
          <tbody>
            {data.map((row) => (
              <tr key={keyExtractor(row)} className="border-b border-slate-100 hover:bg-slate-50 dark:border-neutral-800 dark:hover:bg-neutral-800">
                {columns.map((col) => (
                  <td key={col.key} className="px-4 py-3 text-sm text-slate-700 dark:text-neutral-300">
                    {col.render ? col.render(row) : (row as Record<string, unknown>)[col.key] as ReactNode}
                  </td>
                ))}
                {actions && (
                  <td className="px-4 py-3 text-right">{actions(row)}</td>
                )}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}
