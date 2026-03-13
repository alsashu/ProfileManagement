import { useEffect, useState } from 'react'
import {
  BarChart,
  Bar,
  LineChart,
  Line,
  PieChart,
  Pie,
  Cell,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer,
} from 'recharts'
import { umsService } from '../services/umsService'

const COLORS = ['#0ea5e9', '#8b5cf6', '#10b981', '#f59e0b', '#ef4444']

export default function Analytics() {
  const [summary, setSummary] = useState<{ users: number; applications: number; projects: number; roles: number } | null>(null)
  const [userGrowth, setUserGrowth] = useState<{ date: string; count: number }[]>([])
  const [projectDist, setProjectDist] = useState<{ name: string; value: number }[]>([])
  const [roleDist, setRoleDist] = useState<{ name: string; value: number }[]>([])
  const [activeUsers, setActiveUsers] = useState<{ username: string; email: string; projectCount: number; roleCount: number }[]>([])

  useEffect(() => {
    umsService.analytics.summary().then((r) => setSummary(r.data)).catch(() => {})
    umsService.analytics.userGrowth().then((r) => setUserGrowth(r.data)).catch(() => {})
    umsService.analytics.projectDistribution().then((r) => setProjectDist(r.data)).catch(() => {})
    umsService.analytics.roleDistribution().then((r) => setRoleDist(r.data)).catch(() => {})
    umsService.analytics.activeUsers().then((r) => setActiveUsers(r.data)).catch(() => {})
  }, [])

  const activeUsersChart = activeUsers.map((u, i) => ({
    name: u.username,
    projects: u.projectCount,
    roles: u.roleCount,
    fill: COLORS[i % COLORS.length],
  }))

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-slate-800 dark:text-white">Analytics</h1>

      {/* Summary widgets */}
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
          <p className="text-sm font-medium text-slate-500 dark:text-neutral-400">Total Users</p>
          <p className="mt-2 text-3xl font-bold text-slate-800 dark:text-white">{summary?.users ?? '—'}</p>
        </div>
        <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
          <p className="text-sm font-medium text-slate-500 dark:text-neutral-400">Total Applications</p>
          <p className="mt-2 text-3xl font-bold text-slate-800 dark:text-white">{summary?.applications ?? '—'}</p>
        </div>
        <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
          <p className="text-sm font-medium text-slate-500 dark:text-neutral-400">Total Projects</p>
          <p className="mt-2 text-3xl font-bold text-slate-800 dark:text-white">{summary?.projects ?? '—'}</p>
        </div>
        <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
          <p className="text-sm font-medium text-slate-500 dark:text-neutral-400">Total Roles</p>
          <p className="mt-2 text-3xl font-bold text-slate-800 dark:text-white">{summary?.roles ?? '—'}</p>
        </div>
      </div>

      {/* Charts */}
      <div className="grid gap-6 lg:grid-cols-2">
        <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
          <h2 className="mb-4 text-lg font-semibold text-slate-800 dark:text-white">User Growth</h2>
          <div className="h-64">
            {userGrowth.length > 0 ? (
              <ResponsiveContainer width="100%" height="100%">
                <LineChart data={userGrowth}>
                  <CartesianGrid strokeDasharray="3 3" stroke="#334155" opacity={0.3} />
                  <XAxis dataKey="date" stroke="#94a3b8" fontSize={12} />
                  <YAxis stroke="#94a3b8" fontSize={12} />
                  <Tooltip contentStyle={{ backgroundColor: '#1e293b', border: 'none', borderRadius: 8 }} />
                  <Line type="monotone" dataKey="count" stroke="#0ea5e9" strokeWidth={2} dot={{ fill: '#0ea5e9' }} />
                </LineChart>
              </ResponsiveContainer>
            ) : (
              <p className="flex h-full items-center justify-center text-slate-500">No data</p>
            )}
          </div>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
          <h2 className="mb-4 text-lg font-semibold text-slate-800 dark:text-white">Project Distribution</h2>
          <div className="h-64">
            {projectDist.length > 0 ? (
              <ResponsiveContainer width="100%" height="100%">
                <PieChart>
                  <Pie data={projectDist} dataKey="value" nameKey="name" cx="50%" cy="50%" outerRadius={80} label>
                    {projectDist.map((_, i) => (
                      <Cell key={i} fill={COLORS[i % COLORS.length]} />
                    ))}
                  </Pie>
                  <Tooltip contentStyle={{ backgroundColor: '#1e293b', border: 'none', borderRadius: 8 }} />
                </PieChart>
              </ResponsiveContainer>
            ) : (
              <p className="flex h-full items-center justify-center text-slate-500">No data</p>
            )}
          </div>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
          <h2 className="mb-4 text-lg font-semibold text-slate-800 dark:text-white">Role Distribution</h2>
          <div className="h-64">
            {roleDist.length > 0 ? (
              <ResponsiveContainer width="100%" height="100%">
                <PieChart>
                  <Pie data={roleDist} dataKey="value" nameKey="name" cx="50%" cy="50%" outerRadius={80} label>
                    {roleDist.map((_, i) => (
                      <Cell key={i} fill={COLORS[i % COLORS.length]} />
                    ))}
                  </Pie>
                  <Tooltip contentStyle={{ backgroundColor: '#1e293b', border: 'none', borderRadius: 8 }} />
                </PieChart>
              </ResponsiveContainer>
            ) : (
              <p className="flex h-full items-center justify-center text-slate-500">No data</p>
            )}
          </div>
        </div>

        <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
          <h2 className="mb-4 text-lg font-semibold text-slate-800 dark:text-white">Most Active Users</h2>
          <div className="h-64">
            {activeUsersChart.length > 0 ? (
              <ResponsiveContainer width="100%" height="100%">
                <BarChart data={activeUsersChart} layout="vertical" margin={{ left: 60 }}>
                  <CartesianGrid strokeDasharray="3 3" stroke="#334155" opacity={0.3} />
                  <XAxis type="number" stroke="#94a3b8" fontSize={12} />
                  <YAxis type="category" dataKey="name" stroke="#94a3b8" fontSize={12} width={80} />
                  <Tooltip contentStyle={{ backgroundColor: '#1e293b', border: 'none', borderRadius: 8 }} />
                  <Legend />
                  <Bar dataKey="projects" fill="#0ea5e9" name="Projects" radius={[0, 4, 4, 0]} />
                  <Bar dataKey="roles" fill="#8b5cf6" name="Roles" radius={[0, 4, 4, 0]} />
                </BarChart>
              </ResponsiveContainer>
            ) : (
              <p className="flex h-full items-center justify-center text-slate-500">No data</p>
            )}
          </div>
        </div>
      </div>
    </div>
  )
}
