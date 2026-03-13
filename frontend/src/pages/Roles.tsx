import { useEffect, useState } from 'react'
import { umsService } from '../services/umsService'
import DataTable from '../components/DataTable'
import Button from '../components/Button'
import Modal from '../components/Modal'
import Input from '../components/Input'
import Select from '../components/Select'

interface Role {
  id: number
  applicationId: number
  roleName: string
  description: string | null
}

interface App {
  id: number
  name: string
}

export default function Roles() {
  const [data, setData] = useState<Role[]>([])
  const [apps, setApps] = useState<App[]>([])
  const [modal, setModal] = useState(false)
  const [appId, setAppId] = useState('')
  const [name, setName] = useState('')
  const [desc, setDesc] = useState('')
  const [search, setSearch] = useState('')

  const load = () => {
    umsService.roles.list().then((r) => setData(r.data))
    umsService.applications.list().then((r) => setApps(r.data))
  }
  useEffect(() => { load() }, [])

  const filtered = data.filter((r) =>
    r.roleName.toLowerCase().includes(search.toLowerCase()) ||
    r.description?.toLowerCase().includes(search.toLowerCase())
  )

  const appMap = Object.fromEntries(apps.map((a) => [a.id, a.name]))

  const save = async () => {
    const aid = parseInt(appId, 10)
    if (!name.trim() || !aid) return
    try {
      await umsService.roles.create({
        applicationId: aid,
        roleName: name.trim(),
        description: desc || undefined,
      })
      setModal(false)
      setAppId('')
      setName('')
      setDesc('')
      load()
    } catch {}
  }

  return (
    <div>
      <div className="mb-6 flex items-center justify-between">
        <h1 className="text-2xl font-bold text-slate-800 dark:text-white">Roles</h1>
        <Button onClick={() => { setModal(true); setAppId(''); setName(''); setDesc('') }}>
          Add Role
        </Button>
      </div>
      <DataTable<Role>
        columns={[
          { key: 'roleName', header: 'Role Name' },
          { key: 'applicationId', header: 'Application', render: (r) => appMap[r.applicationId] ?? r.applicationId },
          { key: 'description', header: 'Description' },
        ]}
        data={filtered}
        keyExtractor={(r) => r.id}
        onSearch={setSearch}
        searchPlaceholder="Search roles..."
      />
      <Modal
        open={modal}
        onClose={() => setModal(false)}
        title="Create Role"
        footer={
          <>
            <Button variant="secondary" onClick={() => setModal(false)}>Cancel</Button>
            <Button onClick={save}>Save</Button>
          </>
        }
      >
        <div className="space-y-4">
          <Select
            label="Application"
            options={apps.map((a) => ({ id: a.id, label: a.name }))}
            value={appId}
            onChange={(e) => setAppId(e.target.value)}
          />
          <Input label="Role Name" value={name} onChange={(e) => setName(e.target.value)} required />
          <div>
            <label className="block text-sm font-medium text-slate-700 mb-1">Description</label>
            <textarea
              value={desc}
              onChange={(e) => setDesc(e.target.value)}
              className="w-full rounded-lg border border-slate-200 px-4 py-2"
              rows={2}
            />
          </div>
        </div>
      </Modal>
    </div>
  )
}
