import { useEffect, useState } from 'react'
import { umsService } from '../services/umsService'
import DataTable from '../components/DataTable'
import Button from '../components/Button'
import Modal from '../components/Modal'
import Input from '../components/Input'
import Select from '../components/Select'

interface Project {
  id: number
  applicationId: number
  projectCode: string
  projectName: string
  description: string | null
}

interface App {
  id: number
  name: string
}

export default function Projects() {
  const [data, setData] = useState<Project[]>([])
  const [apps, setApps] = useState<App[]>([])
  const [modal, setModal] = useState(false)
  const [editing, setEditing] = useState<Project | null>(null)
  const [appId, setAppId] = useState('')
  const [name, setName] = useState('')
  const [desc, setDesc] = useState('')
  const [search, setSearch] = useState('')

  const load = () => {
    umsService.projects.list().then((r) => setData(r.data))
    umsService.applications.list().then((r) => setApps(r.data))
  }
  useEffect(() => { load() }, [])

  const filtered = data.filter((p) =>
    p.projectName.toLowerCase().includes(search.toLowerCase()) ||
    p.projectCode?.toLowerCase().includes(search.toLowerCase()) ||
    p.description?.toLowerCase().includes(search.toLowerCase())
  )

  const appMap = Object.fromEntries(apps.map((a) => [a.id, a.name]))

  const save = async () => {
    const aid = parseInt(appId, 10)
    if (!name.trim() || !aid) return
    try {
      if (editing) {
        await umsService.projects.update(editing.id, {
          applicationId: aid,
          projectName: name.trim(),
          description: desc || undefined,
        })
      } else {
        await umsService.projects.create({
          applicationId: aid,
          projectName: name.trim(),
          description: desc || undefined,
        })
      }
      setModal(false)
      setEditing(null)
      setAppId('')
      setName('')
      setDesc('')
      load()
    } catch {}
  }

  const openEdit = (row: Project) => {
    setEditing(row)
    setAppId(String(row.applicationId))
    setName(row.projectName)
    setDesc(row.description || '')
    setModal(true)
  }

  const remove = async (id: number) => {
    if (!confirm('Delete this project?')) return
    try {
      await umsService.projects.delete(id)
      load()
    } catch {}
  }

  return (
    <div>
      <div className="mb-6 flex items-center justify-between">
        <h1 className="text-2xl font-bold text-slate-800 dark:text-white">Projects</h1>
        <Button onClick={() => { setModal(true); setEditing(null); setAppId(''); setName(''); setDesc('') }}>
          Add Project
        </Button>
      </div>
      <DataTable<Project>
        columns={[
          { key: 'projectCode', header: 'Project Code' },
          { key: 'projectName', header: 'Project Name' },
          { key: 'applicationId', header: 'Application', render: (r) => appMap[r.applicationId] ?? r.applicationId },
          { key: 'description', header: 'Description' },
        ]}
        data={filtered}
        keyExtractor={(r) => r.id}
        onSearch={setSearch}
        searchPlaceholder="Search projects..."
        actions={(r) => (
          <div className="flex gap-2 justify-end">
            <Button size="sm" variant="ghost" onClick={() => openEdit(r)}>Edit</Button>
            <Button size="sm" variant="danger" onClick={() => remove(r.id)}>Delete</Button>
          </div>
        )}
      />
      <Modal
        open={modal}
        onClose={() => { setModal(false); setEditing(null) }}
        title={editing ? 'Edit Project' : 'Create Project'}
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
          <Input label="Project Name" value={name} onChange={(e) => setName(e.target.value)} required />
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
