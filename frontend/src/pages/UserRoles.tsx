import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { umsService } from '../services/umsService'
import Button from '../components/Button'
import Select from '../components/Select'

interface User {
  id: number
  username: string
  assignedProjects: string[]
}

interface Project {
  id: number
  applicationId: number
  projectName: string
}

interface Role {
  id: number
  applicationId: number
  roleName: string
}

interface App {
  id: number
  name: string
}

interface Assignment {
  id: number
  userName: string
  applicationName: string
  projectName: string
  roleName: string
}

export default function UserRoles() {
  const [searchParams] = useSearchParams()
  const preUserId = searchParams.get('userId')

  const [users, setUsers] = useState<User[]>([])
  const [projects, setProjects] = useState<Project[]>([])
  const [roles, setRoles] = useState<Role[]>([])
  const [apps, setApps] = useState<App[]>([])
  const [assignments, setAssignments] = useState<Assignment[]>([])

  const [userId, setUserId] = useState(preUserId || '')
  const [projectId, setProjectId] = useState('')
  const [appId, setAppId] = useState('')
  const [roleId, setRoleId] = useState('')

  const [filteredProjects, setFilteredProjects] = useState<Project[]>([])
  const [filteredRoles, setFilteredRoles] = useState<Role[]>([])

  useEffect(() => {
    umsService.users.list().then((r) => setUsers(r.data))
    umsService.projects.list().then((r) => setProjects(r.data))
    umsService.roles.list().then((r) => setRoles(r.data))
    umsService.applications.list().then((r) => setApps(r.data))
  }, [])

  useEffect(() => {
    if (preUserId) setUserId(preUserId)
  }, [preUserId])

  useEffect(() => {
    if (!userId) {
      setAssignments([])
      return
    }
    umsService.userRoles.list(parseInt(userId, 10)).then((r) => setAssignments(r.data))
  }, [userId])

  const selectedUser = users.find((u) => String(u.id) === userId)
  const userProjectNames = new Set(selectedUser?.assignedProjects || [])

  useEffect(() => {
    const projs = projects.filter((p) => userProjectNames.has(p.projectName))
    setFilteredProjects(projs)
    if (projectId && !projs.some((p) => String(p.id) === projectId)) {
      setProjectId('')
    }
  }, [userId, projects, selectedUser, projectId])

  useEffect(() => {
    if (appId) {
      setFilteredRoles(roles.filter((r) => r.applicationId === parseInt(appId, 10)))
    } else {
      setFilteredRoles([])
    }
    setRoleId('')
  }, [appId, roles])

  const assign = async () => {
    const uid = parseInt(userId, 10)
    const pid = parseInt(projectId, 10)
    const aid = parseInt(appId, 10)
    const rid = parseInt(roleId, 10)
    if (!uid || !pid || !aid || !rid) return
    try {
      await umsService.userRoles.assign({ userId: uid, applicationId: aid, projectId: pid, roleId: rid })
      umsService.userRoles.list(uid).then((r) => setAssignments(r.data))
      setProjectId('')
      setAppId('')
      setRoleId('')
    } catch {}
  }

  return (
    <div>
      <h1 className="mb-6 text-2xl font-bold text-slate-800 dark:text-white">Manage Roles</h1>
      <div className="mb-8 rounded-xl border border-slate-200 bg-white p-6 shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
        <h2 className="mb-4 font-medium text-slate-700 dark:text-white">Assign Role to User</h2>
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-5">
          <Select
            label="1. Select User"
            options={users.map((u) => ({ id: u.id, label: u.username }))}
            value={userId}
            onChange={(e) => setUserId(e.target.value)}
            placeholder="Search user..."
          />
          <Select
            label="2. Select Project"
            options={filteredProjects.map((p) => ({ id: p.id, label: p.projectName }))}
            value={projectId}
            onChange={(e) => setProjectId(e.target.value)}
            placeholder="Filtered by user projects"
          />
          <Select
            label="3. Select Application"
            options={apps.map((a) => ({ id: a.id, label: a.name }))}
            value={appId}
            onChange={(e) => setAppId(e.target.value)}
          />
          <Select
            label="4. Select Role"
            options={filteredRoles.map((r) => ({ id: r.id, label: r.roleName }))}
            value={roleId}
            onChange={(e) => setRoleId(e.target.value)}
            placeholder="Filtered by application"
          />
          <div className="flex items-end">
            <Button onClick={assign}>Save Assignment</Button>
          </div>
        </div>
      </div>
      <div className="rounded-xl border border-slate-200 bg-white shadow-sm dark:border-neutral-800 dark:bg-neutral-900">
        <div className="border-b border-slate-200 dark:border-neutral-800 p-4">
          <h2 className="font-medium text-slate-700 dark:text-white">Current Role Assignments</h2>
        </div>
        <table className="w-full">
          <thead>
            <tr className="border-b border-slate-200 bg-slate-50 dark:border-neutral-700 dark:bg-neutral-800">
              <th className="px-4 py-3 text-left text-sm font-medium text-slate-600 dark:text-neutral-300">User</th>
              <th className="px-4 py-3 text-left text-sm font-medium text-slate-600 dark:text-neutral-300">Application</th>
              <th className="px-4 py-3 text-left text-sm font-medium text-slate-600 dark:text-neutral-300">Project</th>
              <th className="px-4 py-3 text-left text-sm font-medium text-slate-600 dark:text-neutral-300">Role</th>
            </tr>
          </thead>
          <tbody>
            {assignments.length === 0 && (
              <tr>
                <td colSpan={4} className="px-4 py-8 text-center text-slate-500 dark:text-neutral-400">
                  Select a user to view assignments
                </td>
              </tr>
            )}
            {assignments.map((a) => (
              <tr key={a.id} className="border-b border-slate-100 dark:border-neutral-800">
                <td className="px-4 py-3 text-sm dark:text-neutral-300">{a.userName}</td>
                <td className="px-4 py-3 text-sm dark:text-neutral-300">{a.applicationName}</td>
                <td className="px-4 py-3 text-sm dark:text-neutral-300">{a.projectName}</td>
                <td className="px-4 py-3 text-sm dark:text-neutral-300">{a.roleName}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}
