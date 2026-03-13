import { NavLink } from 'react-router-dom'

const menuItems = [
  { path: '/', label: 'Dashboard', icon: '📊' },
  { path: '/applications', label: 'Applications', icon: '📱' },
  { path: '/projects', label: 'Projects', icon: '📁' },
  { path: '/roles', label: 'Roles', icon: '🎭' },
  { path: '/users', label: 'Users', icon: '👥' },
  { path: '/user-roles', label: 'Manage Roles', icon: '🔐' },
  { path: '/analytics', label: 'Analytics', icon: '📈' },
  { path: '/reports', label: 'Reports', icon: '📋' },
  { path: '/settings', label: 'Settings', icon: '⚙️' },
]

export default function Sidebar({ open, onToggle }: { open: boolean; onToggle: () => void }) {
  return (
    <aside
      className={`flex flex-col border-r border-slate-200 bg-white shadow-sm transition-all duration-300 dark:border-neutral-800 dark:bg-black ${
        open ? 'w-64' : 'w-20'
      }`}
    >
      <div className="flex h-16 items-center justify-between border-b border-slate-200 px-4 dark:border-neutral-800">
        {open && (
          <span className="text-lg font-semibold text-slate-800 dark:text-white">UMS</span>
        )}
        <button
          onClick={onToggle}
          className="rounded-lg p-2 text-slate-500 hover:bg-slate-100 hover:text-slate-700 dark:text-neutral-400 dark:hover:bg-neutral-800 dark:hover:text-white"
        >
          {open ? '◀' : '▶'}
        </button>
      </div>
      <nav className="flex-1 space-y-1 p-3">
        {menuItems.map((item) => (
          <NavLink
            key={item.path}
            to={item.path}
            end={item.path === '/'}
            className={({ isActive }) =>
              `flex items-center gap-3 rounded-lg px-3 py-2.5 text-sm transition-colors ${
                isActive
                  ? 'bg-primary-100 text-primary-700 dark:bg-neutral-800 dark:text-primary-300'
                  : 'text-slate-600 hover:bg-slate-100 dark:text-neutral-300 dark:hover:bg-neutral-800'
              }`
            }
          >
            <span className="text-lg">{item.icon}</span>
            {open && <span>{item.label}</span>}
          </NavLink>
        ))}
      </nav>
    </aside>
  )
}
