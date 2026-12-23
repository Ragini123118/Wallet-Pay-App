import React, { useState, useEffect } from 'react';
import { Container, Row, Col, Card, Table, Button, Modal, Form, Alert, Spinner } from 'react-bootstrap';
import { useAuth } from '../../context/AuthContext';
import * as projectService from '../../services/projectService';
import * as authService from '../../services/authService';

const Accounts = () => {
  const [accounts, setAccounts] = useState([]);
  const [allAccessibleAccounts, setAllAccessibleAccounts] = useState([]);
  const [projects, setProjects] = useState([]);
  const [projectMembers, setProjectMembers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [showCreateModal, setShowCreateModal] = useState(false);
  const [showWithdrawModal, setShowWithdrawModal] = useState(false);
  const [showTransferModal, setShowTransferModal] = useState(false);
  const [selectedAccount, setSelectedAccount] = useState(null);
  const [formData, setFormData] = useState({
    name: '',
    projectId: '',
    initialBalance: '',
    accountManagerId: ''
  });
  const [withdrawData, setWithdrawData] = useState({
    amount: '',
    description: ''
  });
  const [transferData, setTransferData] = useState({
    fromAccountId: '',
    toAccountId: '',
    amount: '',
    description: ''
  });
  const [submitting, setSubmitting] = useState(false);

  const { user, isProjectAdmin } = useAuth();

  useEffect(() => {
    loadData();
    // Set default account manager to current user
    if (user?.id && !formData.accountManagerId) {
      setFormData(prev => ({
        ...prev,
        accountManagerId: user.id
      }));
    }
  }, [user?.id]);

  const loadData = async () => {
    try {
      setLoading(true);
      setError('');

      const [accountsData, allAccountsData, projectsData, usersData] = await Promise.all([
        projectService.getAccounts(),
        projectService.getAllAccessibleAccounts(),
        projectService.getProjects(),
        authService.getUsers().catch(() => [])
      ]);

      const userOwnedAccounts = accountsData?.filter(account =>
        account.accountManagerId === user?.id
      ) || [];

      const uniqueManagers = new Map();

      if (user?.id) {
        uniqueManagers.set(user.id, {
          id: user.id,
          firstName: user.firstName || '',
          lastName: user.lastName || '',
          email: user.email || '',
          fullName: `${user.firstName || ''} ${user.lastName || ''}`.trim() || user.email,
          source: 'current-user'
        });
      }

      if (usersData && Array.isArray(usersData)) {
        usersData.forEach(userItem => {
          if (userItem.id) {
            uniqueManagers.set(userItem.id, {
              id: userItem.id,
              firstName: userItem.firstName || '',
              lastName: userItem.lastName || '',
              email: userItem.email || '',
              fullName: `${userItem.firstName || ''} ${userItem.lastName || ''}`.trim() || userItem.email,
              source: 'auth-service'
            });
          }
        });
      }

      // Add account managers from existing accounts
      if (accountsData && Array.isArray(accountsData)) {
        accountsData.forEach(account => {
          if (account.accountManagerId && account.accountManagerName) {
            // Only add if not already present from auth service
            if (!uniqueManagers.has(account.accountManagerId)) {
              uniqueManagers.set(account.accountManagerId, {
                id: account.accountManagerId,
                firstName: account.accountManagerName.split(' ')[0] || '',
                lastName: account.accountManagerName.split(' ').slice(1).join(' ') || '',
                email: '', // Not available from account data
                fullName: account.accountManagerName,
                source: 'account-manager'
              });
            }
          }
        });
      }

      // Add project admins from projects
      if (projectsData && Array.isArray(projectsData)) {
        projectsData.forEach(project => {
          if (project.projectAdminId && project.projectAdminName) {
            // Only add if not already present from auth service or accounts
            if (!uniqueManagers.has(project.projectAdminId)) {
              uniqueManagers.set(project.projectAdminId, {
                id: project.projectAdminId,
                firstName: project.projectAdminName.split(' ')[0] || '',
                lastName: project.projectAdminName.split(' ').slice(1).join(' ') || '',
                email: '', // Not available from project data
                fullName: project.projectAdminName,
                source: 'project-admin'
              });
            }
          }
        });
      }

      // Convert map to array and set the state
      const managersArray = Array.from(uniqueManagers.values());

      setAccounts(userOwnedAccounts);
      setAllAccessibleAccounts(allAccountsData || []);
      setProjects(projectsData);
      setProjectMembers(managersArray);
    } catch (err) {
      console.error('Accounts.js: loadData - Error:', err);
      setError(err.message || 'Failed to load data');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateAccount = async (e) => {
    e.preventDefault();
    setSubmitting(true);

    try {
      // Get the selected account manager details
      const selectedManager = projectMembers.find(member => member.id === formData.accountManagerId) || user;

      const accountData = {
        accountName: formData.name,
        projectId: parseInt(formData.projectId),
        accountManagerId: formData.accountManagerId || user?.id || '',
        accountManagerName: selectedManager
          ? `${selectedManager.firstName || ''} ${selectedManager.lastName || ''}`.trim() || selectedManager.username || selectedManager.email || 'Unknown User'
          : `${user?.firstName || ''} ${user?.lastName || ''}`.trim() || user?.username || '',
        initialBalance: parseFloat(formData.initialBalance) || 0,
        isMasterAccount: false
      };

      const result = await projectService.createAccount(accountData);

      setShowCreateModal(false);
      resetForm();

      setTimeout(async () => {
        await loadData();
      }, 500);
    } catch (err) {
      console.error('Accounts.js: Account creation error:', err);
      setError(err.message || 'Failed to create account');
    } finally {
      setSubmitting(false);
    }
  };

  const handleWithdraw = async (e) => {
    e.preventDefault();
    setSubmitting(true);

    try {
      const transactionData = {
        accountId: selectedAccount.id,
        amount: parseFloat(withdrawData.amount),
        description: withdrawData.description,
        type: 'Withdrawal'
      };

      await projectService.withdraw(transactionData);
      setShowWithdrawModal(false);
      setWithdrawData({ amount: '', description: '' });
      loadData();
    } catch (err) {
      setError(err.message || 'Failed to process withdrawal');
    } finally {
      setSubmitting(false);
    }
  };

  const handleTransfer = async (e) => {
    e.preventDefault();
    setSubmitting(true);

    try {
      const amount = parseFloat(transferData.amount);
      const currentBalance = selectedAccount?.balance || 0;

      // Frontend validation for better UX
      if (amount <= 0) {
        setError('Transfer amount must be greater than zero');
        return;
      }

      if (amount > currentBalance) {
        setError(`Insufficient balance. Available: $${currentBalance.toLocaleString()}, Requested: $${amount.toLocaleString()}`);
        return;
      }

      const transactionData = {
        fromAccountId: parseInt(transferData.fromAccountId),
        toAccountId: parseInt(transferData.toAccountId),
        amount: amount,
        description: transferData.description
      };

      await projectService.transfer(transactionData);
      setShowTransferModal(false);
      setTransferData({ fromAccountId: '', toAccountId: '', amount: '', description: '' });
      setError(''); // Clear any previous errors
      loadData();
    } catch (err) {
      setError(err.message || 'Failed to process transfer');
    } finally {
      setSubmitting(false);
    }
  };

  const openWithdrawModal = (account) => {
    setSelectedAccount(account);
    setShowWithdrawModal(true);
  };

  const openTransferModal = (account) => {
    setSelectedAccount(account);
    setTransferData({
      fromAccountId: account.id,
      toAccountId: '',
      amount: '',
      description: ''
    });
    setError(''); // Clear any previous errors
    setShowTransferModal(true);
  };

  // Helper function to validate transfer amount
  const isValidTransferAmount = (amount, balance) => {
    const numAmount = parseFloat(amount);
    return amount && numAmount > 0 && numAmount <= balance;
  };

  const resetForm = () => {
    setFormData({
      name: '',
      projectId: '',
      initialBalance: '',
      accountManagerId: user?.id || '' // Default to current user
    });
  };

  if (loading) {
    return (
      <Container className="mt-3">
        <div className="text-center">
          <Spinner animation="border" role="status">
            <span className="visually-hidden">Loading accounts...</span>
          </Spinner>
          <p className="mt-2">Loading accounts...</p>
        </div>
      </Container>
    );
  }

  return (
    <Container className="mt-3">
      {/* Header */}
      <Row className="mb-4">
        <Col>
          <div className="d-flex justify-content-between align-items-center">
            <div>
              <h2>
                <i className="fas fa-university me-2"></i>
                My Accounts
              </h2>
              <p className="text-muted mb-0">
                Manage your personal accounts and balances
              </p>
            </div>
            {isProjectAdmin() && (
              <Button variant="primary" onClick={() => setShowCreateModal(true)}>
                <i className="fas fa-plus me-2"></i>
                Create Account
              </Button>
            )}
          </div>
        </Col>
      </Row>

      {/* Error Alert */}
      {error && (
        <Alert variant="danger" dismissible onClose={() => setError('')}>
          {error}
        </Alert>
      )}

      {/* Accounts List */}
      <Row>
        <Col>
          <Card>
            <Card.Header>
              <h5 className="mb-0">
                <i className="fas fa-list me-2"></i>
                My Accounts ({accounts.length})
              </h5>
            </Card.Header>
            <Card.Body>
              {accounts.length > 0 ? (
                <Table responsive hover>
                  <thead>
                    <tr>
                      <th>Account Name</th>
                      <th>Project</th>
                      <th>Type</th>
                      <th>Status</th>
                      <th>Balance</th>
                      <th>Owner</th>
                      <th>Created</th>
                      <th>Actions</th>
                    </tr>
                  </thead>
                  <tbody>
                    {accounts.map((account, index) => {
                      const isInactive = account.isActive === false;
                      return (
                        <tr key={account.id} className={isInactive ? 'table-secondary text-muted' : ''}>
                          <td>
                            <div className="d-flex align-items-center">
                              <i className={`fas fa-university ${isInactive ? 'text-muted' : 'text-primary'} me-2`}></i>
                              <span className={`fw-bold ${isInactive ? 'text-decoration-line-through' : ''}`}>
                                {account.accountName}
                              </span>
                            </div>
                          </td>
                          <td>{account.projectName || 'N/A'}</td>
                          <td>
                            <span className={`badge ${account.isMasterAccount ? 'bg-warning' : 'bg-info'}`}>
                              {account.isMasterAccount ? 'Master' : 'Regular'}
                            </span>
                          </td>
                          <td>
                            <span className={`badge ${isInactive ? 'bg-danger' : 'bg-success'}`}>
                              {isInactive ? 'Deleted' : 'Active'}
                            </span>
                          </td>
                          <td>
                            <span className={`fw-bold ${account.balance >= 0 ? 'text-success' : 'text-danger'}`}>
                              ${account.balance?.toLocaleString()}
                            </span>
                          </td>
                          <td>{account.accountManagerName}</td>
                          <td>{account.createdDate ? new Date(account.createdDate).toLocaleDateString() : 'N/A'}</td>
                          <td>
                            {!isInactive ? (
                              <div className="btn-group btn-group-sm">
                                {(isProjectAdmin() || account.accountManagerId === user?.id) && !account.isMasterAccount && (
                                  <Button
                                    variant="outline-danger"
                                    size="sm"
                                    onClick={() => openWithdrawModal(account)}
                                    title="Withdraw for Expenses"
                                  >
                                    <i className="fas fa-minus-circle"></i>
                                  </Button>
                                )}
                                {(isProjectAdmin() || account.accountManagerId === user?.id) && (
                                  <Button
                                    variant="outline-warning"
                                    size="sm"
                                    onClick={() => openTransferModal(account)}
                                    title="Transfer Funds"
                                    className="ms-1"
                                  >
                                    <i className="fas fa-exchange-alt"></i>
                                  </Button>
                                )}
                                <Button
                                  variant="outline-primary"
                                  size="sm"
                                  title="View Details"
                                  className="ms-1"
                                >
                                  <i className="fas fa-eye"></i>
                                </Button>
                                {/* Account deletion is only available to project owners in the Project Accounts management page */}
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
                                <small className="text-muted ms-2">Account Deleted</small>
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
                    {isProjectAdmin()
                      ? "No personal accounts found. Create an account or use 'Manage Accounts' to view all project accounts."
                      : "No accounts available at the moment."}
                  </p>
                  {isProjectAdmin() && (
                    <Button variant="primary" onClick={() => setShowCreateModal(true)}>
                      <i className="fas fa-plus me-2"></i>
                      Create Your First Account
                    </Button>
                  )}
                </div>
              )}
            </Card.Body>
          </Card>
        </Col>
      </Row>

      {/* Create Account Modal */}
      <Modal show={showCreateModal} onHide={() => setShowCreateModal(false)} size="lg">
        <Modal.Header closeButton>
          <Modal.Title>
            <i className="fas fa-plus me-2"></i>
            Create New Account
          </Modal.Title>
        </Modal.Header>
        <Form onSubmit={handleCreateAccount}>
          <Modal.Body>
            <Row>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>Account Name *</Form.Label>
                  <Form.Control
                    type="text"
                    value={formData.name}
                    onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                    placeholder="Enter account name"
                    required
                  />
                </Form.Group>
              </Col>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>Project *</Form.Label>
                  <Form.Select
                    value={formData.projectId}
                    onChange={(e) => setFormData({ ...formData, projectId: e.target.value })}
                    required
                  >
                    <option value="">Select a project</option>
                    {projects.map(project => (
                      <option key={project.id} value={project.id}>
                        {project.name}
                      </option>
                    ))}
                  </Form.Select>
                </Form.Group>
              </Col>
            </Row>

            <Row>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>Account Manager *</Form.Label>
                  <Form.Select
                    value={formData.accountManagerId}
                    onChange={(e) => setFormData({ ...formData, accountManagerId: e.target.value })}
                    required
                  >
                    <option value="">Select account manager</option>
                    {projectMembers.map(member => {
                      const roleInfo = member.source === 'current-user' ? '(You)' :
                        member.source === 'project-admin' ? '(Project Admin)' :
                          member.source === 'account-manager' ? '(Account Manager)' : '';
                      return (
                        <option key={member.id} value={member.id}>
                          {member.fullName} {roleInfo}
                          {member.email ? ` - ${member.email}` : ''}
                        </option>
                      );
                    })}
                  </Form.Select>
                  <Form.Text className="text-muted">
                    Available managers include existing account managers and project admins ({projectMembers.length} found)
                  </Form.Text>
                </Form.Group>
              </Col>
              {/*  <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>Initial Balance ($)</Form.Label>
                  <Form.Control
                    type="number"
                    value={formData.initialBalance}
                    onChange={(e) => setFormData({...formData, initialBalance: e.target.value})}
                    placeholder="0.00"
                    min="0"
                    step="0.01"
                  />
                </Form.Group>
              </Col> */}
            </Row>
          </Modal.Body>
          <Modal.Footer>
            <Button variant="secondary" onClick={() => setShowCreateModal(false)}>
              Cancel
            </Button>
            <Button variant="primary" type="submit" disabled={submitting}>
              {submitting ? (
                <>
                  <Spinner animation="border" size="sm" className="me-2" />
                  Creating...
                </>
              ) : (
                <>
                  <i className="fas fa-plus me-2"></i>
                  Create Account
                </>
              )}
            </Button>
          </Modal.Footer>
        </Form>
      </Modal>

      {/* Withdraw Modal */}
      <Modal show={showWithdrawModal} onHide={() => setShowWithdrawModal(false)}>
        <Modal.Header closeButton>
          <Modal.Title>
            <i className="fas fa-minus-circle me-2"></i>
            Withdraw for Expenses
          </Modal.Title>
        </Modal.Header>
        <Form onSubmit={handleWithdraw}>
          <Modal.Body>
            <div className="mb-3">
              <strong>Account:</strong> {selectedAccount?.accountName}
            </div>
            <div className="mb-3">
              <strong>Current Balance:</strong>
              <span className="ms-2 fw-bold text-success">
                ${selectedAccount?.balance?.toLocaleString()}
              </span>
            </div>

            <Form.Group className="mb-3">
              <Form.Label>Withdrawal Amount ($) *</Form.Label>
              <Form.Control
                type="number"
                value={withdrawData.amount}
                onChange={(e) => setWithdrawData({ ...withdrawData, amount: e.target.value })}
                placeholder="Enter amount to withdraw"
                min="0.01"
                max={selectedAccount?.balance || 0}
                step="0.01"
                required
              />
              <Form.Text className="text-muted">
                Maximum available: ${selectedAccount?.balance?.toLocaleString() || '0'}
              </Form.Text>
            </Form.Group>

            <Form.Group className="mb-3">
              <Form.Label>Expense Description *</Form.Label>
              <Form.Control
                as="textarea"
                rows={3}
                value={withdrawData.description}
                onChange={(e) => setWithdrawData({ ...withdrawData, description: e.target.value })}
                placeholder="Describe what this expense is for (required)"
                required
              />
            </Form.Group>
          </Modal.Body>
          <Modal.Footer>
            <Button variant="secondary" onClick={() => setShowWithdrawModal(false)}>
              Cancel
            </Button>
            <Button variant="danger" type="submit" disabled={submitting}>
              {submitting ? (
                <>
                  <Spinner animation="border" size="sm" className="me-2" />
                  Processing...
                </>
              ) : (
                <>
                  <i className="fas fa-minus-circle me-2"></i>
                  Withdraw Money
                </>
              )}
            </Button>
          </Modal.Footer>
        </Form>
      </Modal>

      {/* Transfer Fund Modal */}
      <Modal show={showTransferModal} onHide={() => setShowTransferModal(false)} size="lg">
        <Modal.Header closeButton>
          <Modal.Title>
            <i className="fas fa-exchange-alt me-2"></i>
            Transfer Funds
          </Modal.Title>
        </Modal.Header>
        <Form onSubmit={handleTransfer}>
          <Modal.Body>
            {error && <Alert variant="danger">{error}</Alert>}

            <Row>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>From Account</Form.Label>
                  <Form.Control
                    type="text"
                    value={selectedAccount?.accountName || ''}
                    disabled
                    className="bg-light"
                  />
                  <Form.Text className="text-muted">
                    Balance: ${selectedAccount?.balance?.toLocaleString() || '0'}
                  </Form.Text>
                </Form.Group>
              </Col>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>To Account *</Form.Label>
                  <Form.Select
                    value={transferData.toAccountId}
                    onChange={(e) => setTransferData({ ...transferData, toAccountId: e.target.value })}
                    required
                  >
                    {/* old code */}
                    {/* <option value="">Select destination account</option>
                    {allAccessibleAccounts
                      .filter(account => account.id !== selectedAccount?.id)
                      .map(account => (
                        <option key={account.id} value={account.id}>
                          {account.accountName} (${account.balance?.toLocaleString()})
                        </option>
                      ))} 

                  </Form.Select>
                  <Form.Text className="text-muted">
                    Showing {allAccessibleAccounts.filter(account => account.id !== selectedAccount?.id).length} available accounts for transfer
                  </Form.Text>*/}
                    {/* new code starts here */}

                    <option value="">Select destination account (same project only)</option>
                    {allAccessibleAccounts
                      .filter(account =>
                        account.id !== selectedAccount?.id &&
                        account.projectId === selectedAccount?.projectId &&
                        account.isActive !== false
                      )
                      .map(account => (
                        <option key={account.id} value={account.id}>
                          {account.accountName} - {account.projectName} (${account.balance?.toLocaleString()})
                        </option>
                      ))}
                  </Form.Select>
                  <Form.Text className="text-muted">
                    Showing {allAccessibleAccounts.filter(account =>
                      account.id !== selectedAccount?.id &&
                      account.projectId === selectedAccount?.projectId &&
                      account.isActive !== false
                    ).length} active accounts in the same project
                  </Form.Text>
                  {allAccessibleAccounts.filter(account =>
                    account.id !== selectedAccount?.id &&
                    account.projectId === selectedAccount?.projectId &&
                    account.isActive !== false
                  ).length === 0 && (
                      <div className="text-danger mt-1">
                        <i className="fas fa-exclamation-triangle me-1"></i>
                        No other active accounts available in this project
                      </div>
                    )}
                  {/* new code ends here */}
                </Form.Group>
              </Col>
            </Row>

            <Row>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>Amount ($) *</Form.Label>
                  <Form.Control
                    type="number"
                    value={transferData.amount}
                    onChange={(e) => setTransferData({ ...transferData, amount: e.target.value })}
                    placeholder="0.00"
                    min="0.01"
                    step="0.01"
                    max={selectedAccount?.balance || 0}
                    required
                    className={
                      transferData.amount &&
                        parseFloat(transferData.amount) > (selectedAccount?.balance || 0)
                        ? 'is-invalid' : ''
                    }
                  />
                  {transferData.amount && parseFloat(transferData.amount) > (selectedAccount?.balance || 0) && (
                    <div className="invalid-feedback">
                      Insufficient balance. Available: ${selectedAccount?.balance?.toLocaleString() || '0'}
                    </div>
                  )}
                  <Form.Text className="text-muted">
                    Maximum available: ${selectedAccount?.balance?.toLocaleString() || '0'}
                  </Form.Text>
                </Form.Group>
              </Col>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>Description</Form.Label>
                  <Form.Control
                    type="text"
                    value={transferData.description}
                    onChange={(e) => setTransferData({ ...transferData, description: e.target.value })}
                    placeholder="Transfer description (optional)"
                  />
                </Form.Group>
              </Col>
            </Row>
          </Modal.Body>
          <Modal.Footer>
            <Button variant="secondary" onClick={() => setShowTransferModal(false)}>
              Cancel
            </Button>
            <Button
              variant="warning"
              type="submit"
              disabled={
                submitting ||
                !transferData.amount ||
                parseFloat(transferData.amount) <= 0 ||
                parseFloat(transferData.amount) > (selectedAccount?.balance || 0)
              }
            >
              {submitting ? (
                <>
                  <Spinner animation="border" size="sm" className="me-2" />
                  Processing...
                </>
              ) : (
                <>
                  <i className="fas fa-exchange-alt me-2"></i>
                  Transfer Funds
                </>
              )}
            </Button>
          </Modal.Footer>
        </Form>
      </Modal>
    </Container>
  );
};

export default Accounts;