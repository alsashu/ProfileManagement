import { useState } from 'react'
import { umsService } from '../services/umsService'
import Button from '../components/Button'
import Select from '../components/Select'
import { exportToCsv, exportToExcel, exportToPdf } from '../utils/exportUtils'

const reportTypes: { id: number; value: string; label: string }[] = [
  { id: 1, value: 'user-access', label: 'User Access Report' },
  { id: 2, value: 'project-access', label: 'Project Access Report' },
  { id: 3, value: 'role-assignment', label: 'Role Assignment Report' },
  { id: 4, value: 'audit-activity', label: 'Audit Activity Report' },
]

export default function Reports() {
  const [reportType, setReportType] = useState('')
  const reportOptions = reportTypes.map((r) => ({ id: r.id, label: r.label }))
  const selectedValue = reportTypes.find((r) => r.value === reportType)?.id
  const [data, setData] = useState<Record<string, unknown>[]>([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const fetchReport = async () => {
    if (!reportType) return
    setLoading(true)
    setError('')
    try {
      const res =
        reportType === 'user-access' ? await umsService.reports.userAccess() :
        reportType === 'project-access' ? await umsService.reports.projectAccess() :
        reportType === 'role-assignment' ? await umsService.reports.roleAssignment() :
        await umsService.reports.auditActivity()
      setData(res.data)
    } catch {
      setError('Failed to load report')
      setData([])
    } finally {
      setLoading(false)
    }
  }

  const getTitle = () => reportTypes.find((r) => r.value === reportType)?.label ?? 'Report'
  const getFilename = () => reportType.replace(/-/g, '_') + '_' + new Date().toISOString().slice(0, 10)

  const handleExport = (format: 'csv' | 'excel' | 'pdf') => {
    if (data.length === 0) return
    const filename = getFilename()
    const title = getTitle()
    if (format === 'csv') exportToCsv(data, filename)
    else if (format === 'excel') exportToExcel(data, filename)
    else exportToPdf(data, filename, title)
  }

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-slate-800 dark:text-white">Reports</h1>

      <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
        <h2 className="mb-4 font-semibold text-slate-800 dark:text-white">Generate Report</h2>
        <div className="flex flex-wrap items-end gap-4">
          <div className="min-w-[200px]">
            <Select
              label="Report Type"
              options={reportOptions}
              value={selectedValue != null ? String(selectedValue) : ''}
              onChange={(e) => { const r = reportTypes.find((x) => x.id === parseInt(e.target.value, 10)); setReportType(r?.value ?? ''); setData([]) }}
              placeholder="Select report..."
            />
          </div>
          <Button onClick={fetchReport} disabled={loading || !reportType}>
            {loading ? 'Loading...' : 'Generate'}
          </Button>
        </div>
      </div>

      {error && (
        <div className="rounded-lg bg-red-50 p-3 text-red-600 dark:bg-red-900/20 dark:text-red-400">{error}</div>
      )}

      {data.length > 0 && (
        <>
          <div className="flex flex-wrap gap-2">
            <Button variant="secondary" size="sm" onClick={() => handleExport('csv')}>Export CSV</Button>
            <Button variant="secondary" size="sm" onClick={() => handleExport('excel')}>Export Excel</Button>
            <Button variant="secondary" size="sm" onClick={() => handleExport('pdf')}>Export PDF</Button>
          </div>
          <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-slate-200 bg-slate-50 dark:border-neutral-700 dark:bg-neutral-800">
                  {Object.keys(data[0]).map((k) => (
                    <th key={k} className="px-4 py-3 text-left font-medium text-slate-700 dark:text-neutral-300">{k}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {data.map((row, i) => (
                  <tr key={i} className="border-b border-slate-100 dark:border-neutral-700">
                    {Object.values(row).map((v, j) => (
                      <td key={j} className="px-4 py-2 text-slate-600 dark:text-neutral-300">{String(v ?? '')}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}
    </div>
  )
}
