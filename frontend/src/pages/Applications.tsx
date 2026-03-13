import { useEffect, useState } from 'react'
import { umsService } from '../services/umsService'
import DataTable from '../components/DataTable'
import Button from '../components/Button'
import Modal from '../components/Modal'
import Input from '../components/Input'

interface App {
  id: number
  name: string
  description: string | null
  createdAt: string
}

export default function Applications() {
  const [data, setData] = useState<App[]>([])
  const [modal, setModal] = useState<'create' | 'edit' | null>(null)
  const [editing, setEditing] = useState<App | null>(null)
  const [name, setName] = useState('')
  const [desc, setDesc] = useState('')
  const [search, setSearch] = useState('')

  const load = () => umsService.applications.list().then((r) => setData(r.data))
  useEffect(() => { load() }, [])

  const filtered = data.filter((a) =>
    a.name.toLowerCase().includes(search.toLowerCase()) ||
    (a.description?.toLowerCase().includes(search.toLowerCase()))
  )

  const save = async () => {
    if (!name.trim()) return
    try {
      if (editing) {
        await umsService.applications.update(editing.id, { name: name.trim(), description: desc || undefined })
      } else {
        await umsService.applications.create({ name: name.trim(), description: desc || undefined })
      }
      setModal(null)
      setEditing(null)
      setName('')
      setDesc('')
      load()
    } catch {}
  }

  const openEdit = (row: App) => {
    setEditing(row)
    setName(row.name)
    setDesc(row.description || '')
    setModal('edit')
  }

  const remove = async (id: number) => {
    if (!confirm('Delete this application?')) return
    try {
      await umsService.applications.delete(id)
      load()
    } catch {}
  }

  return (
    <div>
      <div className="mb-6 flex items-center justify-between">
        <h1 className="text-2xl font-bold text-slate-800 dark:text-white">Applications</h1>
        <Button onClick={() => { setModal('create'); setEditing(null); setName(''); setDesc('') }}>
          Add Application
        </Button>
      </div>
      <DataTable<App>
        columns={[
          { key: 'name', header: 'Name' },
          { key: 'description', header: 'Description' },
          { key: 'createdAt', header: 'Created', render: (r) => new Date(r.createdAt).toLocaleDateString() },
        ]}
        data={filtered}
        keyExtractor={(r) => r.id}
        onSearch={setSearch}
        searchPlaceholder="Search applications..."
        actions={(r) => (
          <div className="flex gap-2 justify-end">
            <Button size="sm" variant="ghost" onClick={() => openEdit(r)}>Edit</Button>
            <Button size="sm" variant="danger" onClick={() => remove(r.id)}>Delete</Button>
          </div>
        )}
      />
      <Modal
        open={!!modal}
        onClose={() => { setModal(null); setEditing(null) }}
        title={editing ? 'Edit Application' : 'Create Application'}
        footer={
          <>
            <Button variant="secondary" onClick={() => setModal(null)}>Cancel</Button>
            <Button onClick={save}>Save</Button>
          </>
        }
      >
        <div className="space-y-4">
          <Input label="Name" value={name} onChange={(e) => setName(e.target.value)} required />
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
