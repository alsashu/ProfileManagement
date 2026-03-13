import api from './api'

export const umsService = {
  applications: {
    list: () => api.get('/applications'),
    get: (id: number) => api.get(`/applications/${id}`),
    create: (data: { name: string; description?: string }) => api.post('/applications', data),
    update: (id: number, data: { name: string; description?: string }) => api.put(`/applications/${id}`, data),
    delete: (id: number) => api.delete(`/applications/${id}`),
  },
  projects: {
    list: (applicationId?: number) => api.get('/projects', { params: applicationId ? { applicationId } : {} }),
    get: (id: number) => api.get(`/projects/${id}`),
    create: (data: { applicationId: number; projectName: string; description?: string }) => api.post('/projects', data),
    update: (id: number, data: { applicationId: number; projectName: string; description?: string }) =>
      api.put(`/projects/${id}`, data),
    delete: (id: number) => api.delete(`/projects/${id}`),
  },
  roles: {
    list: (applicationId?: number) => api.get('/roles', { params: applicationId ? { applicationId } : {} }),
    create: (data: { applicationId: number; roleName: string; description?: string }) => api.post('/roles', data),
  },
  users: {
    list: () => api.get('/users'),
    get: (id: number) => api.get(`/users/${id}`),
    create: (data: { username: string; email: string; userIdentifier: string; password: string; projectIds: number[]; userType?: string }) =>
      api.post('/users', data),
    update: (id: number, data: { username: string; email: string; userIdentifier: string; projectIds: number[] }) =>
      api.put(`/users/${id}`, data),
    delete: (id: number) => api.delete(`/users/${id}`),
  },
  userRoles: {
    list: (userId?: number) => api.get('/userroles', { params: userId ? { userId } : {} }),
    assign: (data: { userId: number; applicationId: number; projectId: number; roleId: number }) =>
      api.post('/userroles', data),
  },
  dashboard: {
    stats: () => api.get('/dashboard/stats'),
    recentActivities: () => api.get('/dashboard/recent-activities'),
  },
  analytics: {
    summary: () => api.get('/analytics/summary'),
    userGrowth: () => api.get('/analytics/user-growth'),
    projectDistribution: () => api.get('/analytics/project-distribution'),
    roleDistribution: () => api.get('/analytics/role-distribution'),
    activeUsers: () => api.get('/analytics/active-users'),
  },
  reports: {
    userAccess: () => api.get('/reports/user-access'),
    projectAccess: () => api.get('/reports/project-access'),
    roleAssignment: () => api.get('/reports/role-assignment'),
    auditActivity: () => api.get('/reports/audit-activity'),
  },
  settings: {
    get: () => api.get('/settings'),
    update: (data: Record<string, Record<string, string>>) => api.put('/settings', data),
  },
}
