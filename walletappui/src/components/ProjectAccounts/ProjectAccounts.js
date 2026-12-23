import React, { useState, useEffect } from 'react';
import { Container, Row, Col, Card, Table, Button, Modal, Alert, Spinner, Badge } from 'react-bootstrap';
import { useAuth } from '../../context/AuthContext';
import * as projectService from '../../services/projectService';
 
const ProjectAccounts = () => {
  const [projects, setProjects] = useState([]);
  const [selectedProject, setSelectedProject] = useState(null);
  const [projectAccounts, setProjectAccounts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [accountsLoading, setAccountsLoading] = useState(false);
  const [error, setError] = useState('');
  const [showDeleteModal, setShowDeleteModal] = useState(false);
  const [accountToDelete, setAccountToDelete] = useState(null);
  const [deleting, setDeleting] = useState(false);
 
  const { user, isProjectAdmin } = useAuth();
 
  useEffect(() => {
    loadProjects();
  }, []);
 
  useEffect(() => {
    if (selectedProject) {
      loadProjectAccounts(selectedProject.id);
    }
  }, [selectedProject]);
 
  const loadProjects = async () => {
    try {
      setLoading(true);
      setError('');
     
      const projectsData = await projectService.getProjects();
     
      // Filter only projects where current user is the actual project owner/creator
      const adminProjects = projectsData.filter(project => {
        const isProjectOwner = project.projectAdminId === user?.id;
        const isOwner = project.ownerId === user?.id;
        return isProjectOwner || isOwner;
      });
     
      setProjects(adminProjects);
     
      // If user has no owned projects, they shouldn't be here
      if (adminProjects.length === 0) {
        setError('Access denied. You don\'t own any projects.');
        return;
      }
     
      // Auto-select first project if available
      if (adminProjects.length > 0) {
        setSelectedProject(adminProjects[0]);
      }
    } catch (err) {
      console.error('Error loading projects:', err);
      setError(err.message || 'Failed to load projects');
    } finally {
      setLoading(false);
    }
  };
 
  const loadProjectAccounts = async (projectId) => {
    try {
      setAccountsLoading(true);
      setError('');
     
      const accountsData = await projectService.getAccountsByProject(projectId);
      setProjectAccounts(accountsData || []);
    } catch (err) {
      console.error('ProjectAccounts: Error loading project accounts:', err);
      setError(err.message || 'Failed to load project accounts');
      setProjectAccounts([]);
    } finally {
      setAccountsLoading(false);
    }
  };
 
  const handleDeleteAccount = async () => {
    if (!accountToDelete) return;
 
    setDeleting(true);
    try {
      await projectService.deleteAccount(accountToDelete.id);
     
      // Refresh accounts list
      if (selectedProject) {
        await loadProjectAccounts(selectedProject.id);
      }
     
      setShowDeleteModal(false);
      setAccountToDelete(null);
      setError('');
    } catch (err) {
      console.error('ProjectAccounts: Error deleting account:', err);
      setError(err.message || 'Failed to delete account');
    } finally {
      setDeleting(false);
    }
  };
 
  const openDeleteModal = (account) => {
    setAccountToDelete(account);
    setShowDeleteModal(true);
  };
 
  const canDeleteAccount = (account) => {
    // Cannot delete master accounts
    if (account.isMasterAccount) {
      return false;
    }
   
    // Only the project owner (who created the project) can delete accounts
    // Must check both that user owns the project AND has ProjectAdmin role
    if (!isProjectAdmin()) {
      return false;
    }
   
    const isProjectOwner = selectedProject && (
      selectedProject.projectAdminId === user?.id ||
      selectedProject.ownerId === user?.id
    );
   
    return isProjectOwner;
  };
 
  const getDeleteTooltip = (account) => {
    if (account.isMasterAccount) {
      return "Master accounts (project budget) cannot be deleted";
    }
   
    // Check if user has ProjectAdmin role
    if (!isProjectAdmin()) {
      return "Only project administrators can delete accounts";
    }
   
    // Check if current user is the project owner
    const isProjectOwner = selectedProject && (
      selectedProject.projectAdminId === user?.id ||
      selectedProject.ownerId === user?.id
    );
   
    if (!isProjectOwner) {
      return "Only the project owner can delete accounts";
    }
   
    if (account.balance > 0) {
      return `Delete account (balance of $${account.balance.toLocaleString()} will be transferred to project budget)`;
    }
    return "Delete this account";
  };
 
  if (!isProjectAdmin()) {
    return (
      <Container className="mt-3">
        <Alert variant="warning">
          <i className="fas fa-exclamation-triangle me-2"></i>
          Access denied. Only project administrators can manage project accounts.
        </Alert>
      </Container>
    );
  }
 
  if (loading) {
    return (
      <Container className="mt-3">
        <div className="text-center">
          <Spinner animation="border" role="status">
            <span className="visually-hidden">Loading projects...</span>
          </Spinner>
          <p className="mt-2">Loading your projects...</p>
        </div>
      </Container>
    );
  }
 
  // Show access denied if user has no owned projects or there's an access error
  if (error && error.includes('Access denied')) {
    return (
      <Container className="mt-3">
        <Alert variant="danger">
          <i className="fas fa-exclamation-triangle me-2"></i>
          {error}
        </Alert>
      </Container>
    );
  }
 
  // Show general error
  if (error) {
    return (
      <Container className="mt-3">
        <Alert variant="danger">
          <i className="fas fa-exclamation-triangle me-2"></i>
          {error}
        </Alert>
      </Container>
    );
  }
 
  // Show access denied if user has no owned projects
  if (projects.length === 0) {
    return (
      <Container className="mt-3">
        <Alert variant="warning">
          <i className="fas fa-exclamation-triangle me-2"></i>
          Access denied. You don't own any projects. Only project owners can manage project accounts.
        </Alert>
      </Container>
    );
  }
 
  // Additional safety check: if selected project exists but user is not the owner
  if (selectedProject) {
    const isActualOwner = selectedProject.projectAdminId === user?.id || selectedProject.ownerId === user?.id;
    if (!isActualOwner) {
      return (
        <Container className="mt-3">
          <Alert variant="danger">
            <i className="fas fa-exclamation-triangle me-2"></i>
            Access denied. You are not the owner of the selected project. Only project owners can manage accounts.
          </Alert>
        </Container>
      );
    }
  }
 
  return (
    <Container className="mt-3">
      {/* Header */}
      <Row className="mb-4">
        <Col>
          <div className="d-flex justify-content-between align-items-center">
            <div>
              <h2>
                <i className="fas fa-cogs me-2"></i>
                Project Account Management
              </h2>
              <p className="text-muted mb-0">
                Manage accounts for your projects
              </p>
            </div>
          </div>
        </Col>
      </Row>
 
      {/* Error Alert */}
      {error && (
        <Alert variant="danger" dismissible onClose={() => setError('')}>
          {error}
        </Alert>
      )}
 
      {projects.length === 0 ? (
        <Alert variant="info">
          <i className="fas fa-info-circle me-2"></i>
          You don't have any projects to manage. Create a project first to manage accounts.
        </Alert>
      ) : (
        <Row>
          {/* Project Selection */}
          <Col md={4}>
            <Card>
              <Card.Header>
                <h5 className="mb-0">
                  <i className="fas fa-folder me-2"></i>
                  Your Projects ({projects.length})
                </h5>
              </Card.Header>
              <Card.Body className="p-0">
                <div className="list-group list-group-flush">
                  {projects.map(project => (
                    <button
                      key={project.id}
                      className={`list-group-item list-group-item-action ${
                        selectedProject?.id === project.id ? 'active' : ''
                      }`}
                      onClick={() => setSelectedProject(project)}
                    >
                      <div className="d-flex justify-content-between align-items-center">
                        <div>
                          <h6 className="mb-1">{project.name}</h6>
                          <small className={selectedProject?.id === project.id ? 'text-light' : 'text-muted'}>
                            Budget: ${project.budget?.toLocaleString() || '0'}
                          </small>
                        </div>
                        <Badge bg={selectedProject?.id === project.id ? 'light' : 'primary'}>
                          {project.accountsCount || 0} accounts
                        </Badge>
                      </div>
                    </button>
                  ))}
                </div>
              </Card.Body>
            </Card>
          </Col>
 
          {/* Project Accounts */}
          <Col md={8}>
            {selectedProject ? (
              <Card>
                <Card.Header>
                  <div className="d-flex justify-content-between align-items-center">
                    <h5 className="mb-0">
                      <i className="fas fa-university me-2"></i>
                      Accounts in {selectedProject.name}
                    </h5>
                    <div className="text-muted">
                      <small>
                        Budget: ${selectedProject.budget?.toLocaleString() || '0'} |
                        Allocated: ${selectedProject.allocated?.toLocaleString() || '0'} |
                        Spent: ${selectedProject.spent?.toLocaleString() || '0'}
                      </small>
                    </div>
                  </div>
                </Card.Header>
                <Card.Body>
                  {accountsLoading ? (
                    <div className="text-center py-3">
                      <Spinner animation="border" size="sm" />
                      <span className="ms-2">Loading accounts...</span>
                    </div>
                  ) : projectAccounts.length > 0 ? (
                    <Table responsive hover>
                      <thead>
                        <tr>
                          <th>Account Name</th>
                          <th>Type</th>
                          <th>Status</th>
                          <th>Manager</th>
                          <th>Balance</th>
                          <th>Created</th>
                          <th>Actions</th>
                        </tr>
                      </thead>
                      <tbody>
                        {projectAccounts.map(account => {
                          const isInactive = account.isActive === false;
                          return (
                          <tr key={account.id} className={isInactive ? 'table-secondary text-muted' : ''}>
                            <td>
                              <div className="d-flex align-items-center">
                                <i className={`fas ${account.isMasterAccount ? 'fa-crown' : 'fa-university'} ${isInactive ? 'text-muted' : 'text-primary'} me-2`}></i>
                                <span className={`fw-bold ${isInactive ? 'text-decoration-line-through' : ''}`}>
                                  {account.accountName}
                                </span>
                              </div>
                            </td>
                            <td>
                              <Badge bg={account.isMasterAccount ? 'warning' : 'secondary'}>
                                {account.isMasterAccount ? 'Master' : 'Regular'}
                              </Badge>
                            </td>
                            <td>
                              <Badge bg={isInactive ? 'danger' : 'success'}>
                                {isInactive ? 'Deleted' : 'Active'}
                              </Badge>
                            </td>
                            <td>{account.accountManagerName || 'N/A'}</td>
                            <td>
                              <span className={`fw-bold ${account.balance >= 0 ? 'text-success' : 'text-danger'}`}>
                                ${account.balance?.toLocaleString() || '0'}
                              </span>
                            </td>
                            <td>
                              {account.createdDate
                                ? new Date(account.createdDate).toLocaleDateString()
                                : 'N/A'}
                            </td>
                            <td>
                              {!isInactive ? (
                                <div className="btn-group btn-group-sm">
                                  <Button
                                    variant="outline-primary"
                                    size="sm"
                                    title="View Details"
                                  >
                                    <i className="fas fa-eye"></i>
                                  </Button>
                                  <Button
                                    variant={canDeleteAccount(account) ? "outline-danger" : "outline-secondary"}
                                    size="sm"
                                    disabled={!canDeleteAccount(account)}
                                    onClick={() => openDeleteModal(account)}
                                    title={getDeleteTooltip(account)}
                                    className="ms-1"
                                  >
                                    <i className="fas fa-trash"></i>
                                  </Button>
                                </div>
                              ) : (
                                <div className="btn-group btn-group-sm">
                                  <Button
                                    variant="outline-secondary"
                                    size="sm"
                                    title="View Details (Read Only)"
                                    disabled
                                  >
                                    <i className="fas fa-eye"></i>
                                  </Button>
                                  <small className="text-muted ms-2">Deleted</small>
                                </div>
                              )}
                            </td>
                          </tr>
                          );
                        })}
                      </tbody>
                    </Table>
                  ) : (
                    <div className="text-center py-5">
                      <i className="fas fa-university fa-3x text-muted mb-3"></i>
                      <h5>No Accounts Found</h5>
                      <p className="text-muted">
                        This project doesn't have any accounts yet.
                      </p>
                    </div>
                  )}
                </Card.Body>
              </Card>
            ) : (
              <Card>
                <Card.Body className="text-center py-5">
                  <i className="fas fa-arrow-left fa-3x text-muted mb-3"></i>
                  <h5>Select a Project</h5>
                  <p className="text-muted">
                    Select a project from the left panel to view its accounts.
                  </p>
                </Card.Body>
              </Card>
            )}
          </Col>
        </Row>
      )}
 
      {/* Delete Confirmation Modal */}
      <Modal show={showDeleteModal} onHide={() => setShowDeleteModal(false)}>
        <Modal.Header closeButton>
          <Modal.Title>
            <i className="fas fa-exclamation-triangle text-danger me-2"></i>
            Confirm Account Deletion
          </Modal.Title>
        </Modal.Header>
        <Modal.Body>
          <div className="mb-3">
            <strong>Are you sure you want to delete this account?</strong>
          </div>
         
          {accountToDelete && (
            <div className="mb-3">
              <div className="bg-light p-3 rounded">
                <div className="row">
                  <div className="col-sm-4"><strong>Account Name:</strong></div>
                  <div className="col-sm-8">{accountToDelete.accountName}</div>
                </div>
                <div className="row">
                  <div className="col-sm-4"><strong>Type:</strong></div>
                  <div className="col-sm-8">
                    <Badge bg={accountToDelete.isMasterAccount ? 'warning' : 'secondary'}>
                      {accountToDelete.isMasterAccount ? 'Master' : 'Regular'}
                    </Badge>
                  </div>
                </div>
                <div className="row">
                  <div className="col-sm-4"><strong>Balance:</strong></div>
                  <div className="col-sm-8">
                    <span className={`fw-bold ${accountToDelete.balance >= 0 ? 'text-success' : 'text-danger'}`}>
                      ${accountToDelete.balance?.toLocaleString() || '0'}
                    </span>
                  </div>
                </div>
                <div className="row">
                  <div className="col-sm-4"><strong>Manager:</strong></div>
                  <div className="col-sm-8">{accountToDelete.accountManagerName || 'N/A'}</div>
                </div>
              </div>
            </div>
          )}
 
          <Alert variant="warning">
            <i className="fas fa-exclamation-triangle me-2"></i>
            <strong>Warning:</strong> This action cannot be undone. All account data will be permanently deleted.
            {accountToDelete?.balance > 0 && (
              <div className="mt-2">
                <i className="fas fa-info-circle me-2"></i>
                <strong>Note:</strong> The account balance of ${accountToDelete.balance?.toLocaleString()} will be automatically transferred to the project budget before deletion.
              </div>
            )}
          </Alert>
        </Modal.Body>
        <Modal.Footer>
          <Button variant="secondary" onClick={() => setShowDeleteModal(false)}>
            Cancel
          </Button>
          <Button
            variant="danger"
            onClick={handleDeleteAccount}
            disabled={deleting}
          >
            {deleting ? (
              <>
                <Spinner animation="border" size="sm" className="me-2" />
                Deleting...
              </>
            ) : (
              <>
                <i className="fas fa-trash me-2"></i>
                Delete Account
              </>
            )}
          </Button>
        </Modal.Footer>
      </Modal>
    </Container>
  );
};
 
export default ProjectAccounts;