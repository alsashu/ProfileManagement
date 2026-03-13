import { describe, it, expect, vi, beforeEach } from 'vitest'
import api from './api'
import { umsService } from './umsService'

vi.mock('./api', () => ({
  default: {
    get: vi.fn(),
    post: vi.fn(),
    put: vi.fn(),
    delete: vi.fn(),
  },
}))

describe('umsService', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  describe('applications', () => {
    it('list calls GET /applications', async () => {
      vi.mocked(api.get).mockResolvedValue({ data: [] })
      await umsService.applications.list()
      expect(api.get).toHaveBeenCalledWith('/applications')
    })
    it('create calls POST /applications', async () => {
      vi.mocked(api.post).mockResolvedValue({ data: { id: 1, name: 'App1' } })
      await umsService.applications.create({ name: 'App1', description: 'Desc' })
      expect(api.post).toHaveBeenCalledWith('/applications', { name: 'App1', description: 'Desc' })
    })
  })

  describe('projects', () => {
    it('list calls GET /projects', async () => {
      vi.mocked(api.get).mockResolvedValue({ data: [] })
      await umsService.projects.list()
      expect(api.get).toHaveBeenCalledWith('/projects', { params: {} })
    })
    it('list with applicationId adds query param', async () => {
      vi.mocked(api.get).mockResolvedValue({ data: [] })
      await umsService.projects.list(1)
      expect(api.get).toHaveBeenCalledWith('/projects', { params: { applicationId: 1 } })
    })
    it('create calls POST /projects', async () => {
      vi.mocked(api.post).mockResolvedValue({ data: {} })
      await umsService.projects.create({ applicationId: 1, projectName: 'Proj1' })
      expect(api.post).toHaveBeenCalledWith('/projects', { applicationId: 1, projectName: 'Proj1' })
    })
  })

  describe('roles', () => {
    it('list calls GET /roles', async () => {
      vi.mocked(api.get).mockResolvedValue({ data: [] })
      await umsService.roles.list()
      expect(api.get).toHaveBeenCalledWith('/roles', { params: {} })
    })
    it('create calls POST /roles', async () => {
      vi.mocked(api.post).mockResolvedValue({ data: {} })
      await umsService.roles.create({ applicationId: 1, roleName: 'Admin' })
      expect(api.post).toHaveBeenCalledWith('/roles', { applicationId: 1, roleName: 'Admin' })
    })
  })

  describe('users', () => {
    it('list calls GET /users', async () => {
      vi.mocked(api.get).mockResolvedValue({ data: [] })
      await umsService.users.list()
      expect(api.get).toHaveBeenCalledWith('/users')
    })
    it('create calls POST /users with userType when provided', async () => {
      vi.mocked(api.post).mockResolvedValue({ data: {} })
      await umsService.users.create({
        username: 'u',
        email: 'u@t.com',
        userIdentifier: 'U1',
        password: 'Pass@1',
        projectIds: [],
        userType: 'Admin',
      })
      expect(api.post).toHaveBeenCalledWith('/users', expect.objectContaining({ userType: 'Admin' }))
    })
    it('create includes projectIds', async () => {
      vi.mocked(api.post).mockResolvedValue({ data: {} })
      await umsService.users.create({
        username: 'u',
        email: 'u@t.com',
        userIdentifier: 'U1',
        password: 'Pass@1',
        projectIds: [1, 2],
      })
      expect(api.post).toHaveBeenCalledWith('/users', expect.objectContaining({ projectIds: [1, 2] }))
    })
  })

  describe('userRoles', () => {
    it('list with userId adds query param', async () => {
      vi.mocked(api.get).mockResolvedValue({ data: [] })
      await umsService.userRoles.list(5)
      expect(api.get).toHaveBeenCalledWith('/userroles', { params: { userId: 5 } })
    })
  })
})
