import { useEffect, useState } from 'react'
import { umsService } from '../services/umsService'
import Button from '../components/Button'
import Input from '../components/Input'

type SettingsData = Record<string, Record<string, string>>

export default function Settings() {
  const [settings, setSettings] = useState<SettingsData>({})
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    umsService.settings.get()
      .then((r) => setSettings(r.data || {}))
      .catch(() => setSettings({}))
      .finally(() => setLoading(false))
  }, [])

  const update = (category: string, key: string, value: string) => {
    setSettings((s) => ({
      ...s,
      [category]: { ...(s[category] || {}), [key]: value },
    }))
  }

  const save = async () => {
    setSaving(true)
    try {
      await umsService.settings.update(settings)
    } finally {
      setSaving(false)
    }
  }

  const Section = ({ title, category, fields }: { title: string; category: string; fields: { key: string; label: string; type?: string }[] }) => (
    <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
      <h2 className="mb-4 font-semibold text-slate-800 dark:text-white">{title}</h2>
      <div className="space-y-4">
        {fields.map((f) => (
          <Input
            key={f.key}
            label={f.label}
            type={f.type || 'text'}
            value={settings[category]?.[f.key] ?? ''}
            onChange={(e) => update(category, f.key, e.target.value)}
          />
        ))}
      </div>
    </div>
  )

  if (loading) return <p className="text-slate-500 dark:text-neutral-400">Loading settings...</p>

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-bold text-slate-800 dark:text-white">Settings</h1>
        <Button onClick={save} disabled={saving}>{saving ? 'Saving...' : 'Save Changes'}</Button>
      </div>

      <div className="grid gap-6 lg:grid-cols-2">
        <Section title="General Settings" category="General" fields={[
          { key: 'SystemName', label: 'System Name' },
          { key: 'DefaultTimezone', label: 'Default Timezone' },
        ]} />
        <Section title="Security Settings" category="Security" fields={[
          { key: 'TokenExpiryHours', label: 'Token Expiry (hours)' },
          { key: 'SessionTimeoutMinutes', label: 'Session Timeout (minutes)' },
        ]} />
        <Section title="User Settings" category="User" fields={[
          { key: 'DefaultUserStatus', label: 'Default User Status' },
          { key: 'EmailNotifications', label: 'Email Notifications (true/false)' },
        ]} />
      </div>

      <p className="text-sm text-slate-500 dark:text-neutral-400">Use the theme toggle in the navigation bar for Day/Night view.</p>
    </div>
  )
}
