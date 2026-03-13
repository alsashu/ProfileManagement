import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { umsService } from '../services/umsService'

interface Stats {
  users: number
  applications: number
  projects: number
}

interface Activity {
  username: string
  email: string
  createdAt: string
}

export default function Dashboard() {
  const [stats, setStats] = useState<Stats | null>(null)
  const [activities, setActivities] = useState<Activity[]>([])

  useEffect(() => {
    umsService.dashboard.stats().then((r) => setStats(r.data))
    umsService.dashboard.recentActivities().then((r) => setActivities(r.data))
  }, [])

  return (
    <div>
      <h1 className="mb-6 text-2xl font-bold text-slate-800 dark:text-white">Dashboard</h1>
      <div className="mb-8 grid gap-6 sm:grid-cols-2 lg:grid-cols-4">
        <Link to="/users" className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm transition-shadow hover:shadow-md dark:border-neutral-800 dark:bg-neutral-900">
          <p className="text-sm font-medium text-slate-500 dark:text-neutral-400">Total Users</p>
          <p className="mt-2 text-3xl font-bold text-slate-800 dark:text-white">{stats?.users ?? '—'}</p>
        </Link>
        <Link to="/applications" className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm transition-shadow hover:shadow-md dark:border-neutral-800 dark:bg-neutral-900">
          <p className="text-sm font-medium text-slate-500 dark:text-neutral-400">Applications</p>
          <p className="mt-2 text-3xl font-bold text-slate-800 dark:text-white">{stats?.applications ?? '—'}</p>
        </Link>
        <Link to="/projects" className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm transition-shadow hover:shadow-md dark:border-neutral-800 dark:bg-neutral-900">
          <p className="text-sm font-medium text-slate-500 dark:text-neutral-400">Projects</p>
          <p className="mt-2 text-3xl font-bold text-slate-800 dark:text-white">{stats?.projects ?? '—'}</p>
        </Link>
        <Link to="/users" className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm transition-shadow hover:shadow-md dark:border-neutral-800 dark:bg-neutral-900">
          <p className="text-sm font-medium text-slate-500 dark:text-neutral-400">Quick Actions</p>
          <p className="mt-2 text-sm text-primary-600 dark:text-primary-400 hover:underline">Create User →</p>
        </Link>
      </div>
      <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
        <h2 className="mb-4 text-lg font-semibold text-slate-800 dark:text-white">Recent Activities</h2>
        <div className="space-y-3">
          {activities.length === 0 && <p className="text-slate-500 dark:text-neutral-400">No recent activity</p>}
          {activities.map((a, i) => (
            <div key={i} className="flex items-center justify-between border-b border-slate-100 dark:border-neutral-800 py-2 last:border-0">
              <span className="font-medium text-slate-700 dark:text-white">{a.username}</span>
              <span className="text-sm text-slate-500 dark:text-neutral-400">{new Date(a.createdAt).toLocaleDateString()}</span>
            </div>
          ))}
        </div>
      </div>
    </div>
  )
}
