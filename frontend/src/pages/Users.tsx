import { useEffect, useState } from 'react'
import { umsService } from '../services/umsService'
import { useAuth } from '../hooks/useAuth'
import DataTable from '../components/DataTable'
import Button from '../components/Button'
import Modal from '../components/Modal'
import Input from '../components/Input'
import Select from '../components/Select'
import MultiSelect from '../components/MultiSelect'

interface User {
  id: number
  username: string
  email: string
  userIdentifier: string
  status: string
  createdAt: string
  assignedProjects: string[]
  userType?: string
}

function formatAccessLevel(userType: string | undefined): string {
  if (!userType) return '—'
  if (userType === 'SuperAdmin') return 'Super Admin'
  if (userType === 'Admin') return 'Admin'
  if (userType === 'User') return 'User'
  return userType
}

interface Project {
  id: number
  applicationId: number
  projectName: string
}

interface App {
  id: number
  name: string
}

export default function Users() {
  const { user: currentUser } = useAuth()
  const isSuperAdmin = currentUser?.userType === 'SuperAdmin'
  const [data, setData] = useState<User[]>([])
  const [apps, setApps] = useState<App[]>([])
  const [projects, setProjects] = useState<Project[]>([])
  const [modal, setModal] = useState<'create' | 'edit' | 'view' | null>(null)
  const [editing, setEditing] = useState<User | null>(null)
  const [username, setUsername] = useState('')
  const [email, setEmail] = useState('')
  const [userIdentifier, setUserIdentifier] = useState('')
  const [password, setPassword] = useState('')
  const [appId, setAppId] = useState('')
  const [projectIds, setProjectIds] = useState<number[]>([])
  const [userType, setUserType] = useState('User')
  const [search, setSearch] = useState('')

  const load = () => {
    umsService.users.list().then((r) => setData(r.data))
    umsService.applications.list().then((r) => setApps(r.data))
    umsService.projects.list().then((r) => setProjects(r.data))
  }
  useEffect(() => { load() }, [])

  const filteredProjects = appId
    ? projects.filter((p) => p.applicationId === parseInt(appId, 10))
    : []

  const projectOptions = filteredProjects.map((p) => ({ id: p.id, label: p.projectName }))

  const filtered = data.filter(
    (u) =>
      u.username.toLowerCase().includes(search.toLowerCase()) ||
      u.email.toLowerCase().includes(search.toLowerCase()) ||
      u.userIdentifier.toLowerCase().includes(search.toLowerCase())
  )

  const openEdit = (row: User) => {
    setEditing(row)
    setUsername(row.username)
    setEmail(row.email)
    setUserIdentifier(row.userIdentifier)
    setProjectIds([])
    setModal('edit')
    umsService.users.get(row.id).then((r) => {
      const names = r.data.assignedProjects || []
      const projIds = projects.filter((p) => names.includes(p.projectName)).map((p) => p.id)
      setProjectIds(projIds)
      const firstProj = projects.find((p) => names.includes(p.projectName))
      if (firstProj) setAppId(String(firstProj.applicationId))
    })
  }

  const openView = (row: User) => {
    setEditing(row)
    setModal('view')
  }

  const save = async () => {
    if (!username.trim() || !email.trim() || !userIdentifier.trim()) return
    if (modal === 'create' && !password.trim()) return
    try {
      if (editing) {
        await umsService.users.update(editing.id, {
          username: username.trim(),
          email: email.trim(),
          userIdentifier: userIdentifier.trim(),
          projectIds,
        })
      } else {
        await umsService.users.create({
          username: username.trim(),
          email: email.trim(),
          userIdentifier: userIdentifier.trim(),
          password: password.trim(),
          projectIds,
          userType: modal === 'create' ? userType : undefined,
        })
      }
      setModal(null)
      setEditing(null)
      resetForm()
      load()
    } catch {}
  }

  const resetForm = () => {
    setUsername('')
    setEmail('')
    setUserIdentifier('')
    setPassword('')
    setAppId('')
    setProjectIds([])
    setUserType('User')
  }

  const remove = async (id: number) => {
    if (!confirm('Delete this user?')) return
    try {
      await umsService.users.delete(id)
      load()
    } catch {}
  }

  return (
    <div>
      <div className="mb-6 flex items-center justify-between">
        <h1 className="text-2xl font-bold text-slate-800 dark:text-white">Users</h1>
        <Button
          onClick={() => {
            setModal('create')
            setEditing(null)
            resetForm()
          }}
        >
          Add User
        </Button>
      </div>
      <DataTable<User>
        columns={[
          { key: 'username', header: 'Username' },
          { key: 'email', header: 'Email' },
          { key: 'userIdentifier', header: 'User ID' },
          {
            key: 'userType',
            header: 'Role / Access',
            render: (r) => formatAccessLevel(r.userType),
          },
          {
            key: 'assignedProjects',
            header: 'Assigned Projects',
            render: (r) => r.assignedProjects?.join(', ') || '—',
          },
          {
            key: 'createdAt',
            header: 'Created Date',
            render: (r) => new Date(r.createdAt).toLocaleDateString(),
          },
        ]}
        data={filtered}
        keyExtractor={(r) => r.id}
        onSearch={setSearch}
        searchPlaceholder="Search users..."
        actions={(r) => (
          <div className="flex gap-2 justify-end">
            <Button size="sm" variant="ghost" onClick={() => openView(r)}>View</Button>
            <Button size="sm" variant="ghost" onClick={() => openEdit(r)}>Edit</Button>
            <Button size="sm" variant="danger" onClick={() => remove(r.id)}>Delete</Button>
            <Button size="sm" onClick={() => (window.location.href = `/user-roles?userId=${r.id}`)}>
              Manage Roles
            </Button>
          </div>
        )}
      />
      <Modal
        open={!!modal && modal !== 'view'}
        onClose={() => {
          setModal(null)
          setEditing(null)
        }}
        title={editing ? 'Edit User' : 'Create User'}
        footer={
          <>
            <Button variant="secondary" onClick={() => setModal(null)}>Cancel</Button>
            <Button onClick={save}>Save</Button>
          </>
        }
      >
        <div className="space-y-4">
          <Input
            label="Username"
            value={username}
            onChange={(e) => setUsername(e.target.value)}
            required
            readOnly={!!editing}
          />
          <Input
            label="Email"
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
          <Input
            label="User Identifier"
            value={userIdentifier}
            onChange={(e) => setUserIdentifier(e.target.value)}
            required
          />
          {!editing && (
            <>
              <Input
                label="Password"
                type="password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
              />
              <Select
                label="User Type"
                options={[
                  { id: 'User', label: 'User' },
                  ...(isSuperAdmin ? [{ id: 'Admin', label: 'Admin' }] : []),
                ]}
                value={userType}
                onChange={(e) => setUserType(e.target.value)}
                placeholder="Select user type"
              />
            </>
          )}
          <Select
            label="Application"
            options={apps.map((a) => ({ id: a.id, label: a.name }))}
            value={appId}
            onChange={(e) => {
              setAppId(e.target.value)
              setProjectIds([])
            }}
            placeholder="Select application to filter projects"
          />
          <div>
            <label className="block text-sm font-medium text-slate-700 mb-1">Projects (filtered by application)</label>
            <MultiSelect
              options={projectOptions}
              value={projectIds}
              onChange={setProjectIds}
              placeholder="Select projects..."
              searchPlaceholder="Search projects"
            />
          </div>
        </div>
      </Modal>
      <Modal
        open={modal === 'view'}
        onClose={() => { setModal(null); setEditing(null) }}
        title="User Details"
      >
        {editing && (
          <div className="space-y-2">
            <p><strong>Username:</strong> {editing.username}</p>
            <p><strong>Email:</strong> {editing.email}</p>
            <p><strong>User ID:</strong> {editing.userIdentifier}</p>
            <p><strong>Role / Access:</strong> {formatAccessLevel(editing.userType)}</p>
            <p><strong>Status:</strong> {editing.status}</p>
            <p><strong>Projects:</strong> {editing.assignedProjects?.join(', ') || '—'}</p>
            <p><strong>Created:</strong> {new Date(editing.createdAt).toLocaleDateString()}</p>
          </div>
        )}
      </Modal>
    </div>
  )
}
