import React, { useState, useEffect } from 'react';
import { Container, Row, Col, Card, Button, Table, Modal, Form, Alert, Spinner, Badge } from 'react-bootstrap';
import { useAuth } from '../../context/AuthContext';
import * as projectService from '../../services/projectService';

const PaymentRequests = () => {
  const [paymentRequests, setPaymentRequests] = useState([]);
  const [accounts, setAccounts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [showCreateModal, setShowCreateModal] = useState(false);
  const [showApprovalModal, setShowApprovalModal] = useState(false);
  const [selectedRequest, setSelectedRequest] = useState(null);
  const [formData, setFormData] = useState({
    fromAccountId: '',
    toAccountId: '',
    amount: '',
    description: '',
    priority: 'Normal'
  });
  const [approvalData, setApprovalData] = useState({
    action: '',
    comments: ''
  });
  const [submitting, setSubmitting] = useState(false);
  const [filter, setFilter] = useState('all');

  const { user, isProjectAdmin, isAccountManager } = useAuth();

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      setError('');
      
      const [requestsData, accountsData] = await Promise.all([
        projectService.getPaymentRequests(),
        projectService.getAllAccessibleAccounts()
      ]);
      
      setPaymentRequests(requestsData);
      setAccounts(accountsData);
      
      const userAccountsFiltered = accountsData.filter(account => 
        account.ownerId === user?.id || account.hasAccess
      );
    } catch (err) {
      console.error('PaymentRequests.js: Error loading data:', err);
      setError(err.message || 'Failed to load payment requests');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateRequest = async (e) => {
    e.preventDefault();
    setSubmitting(true);

    try {
      const requestData = {
        fromAccountId: parseInt(formData.fromAccountId),
        toAccountId: parseInt(formData.toAccountId),
        amount: parseFloat(formData.amount),
        description: formData.description,
        priority: formData.priority
      };

      await projectService.createPaymentRequest(requestData);
      setShowCreateModal(false);
      resetForm();
      loadData();
    } catch (err) {
      setError(err.message || 'Failed to create payment request');
    } finally {
      setSubmitting(false);
    }
  };

  const handleApprovalAction = async (e) => {
    e.preventDefault();
    setSubmitting(true);

    try {
      const actionData = {
        notes: approvalData.notes || ''
      };

      if (approvalData.action === 'approve') {
        const result = await projectService.approvePaymentRequest(selectedRequest.id, actionData);
      } else {
        const result = await projectService.rejectPaymentRequest(selectedRequest.id, actionData);
      }

      setShowApprovalModal(false);
      setApprovalData({ action: '', comments: '' });
      loadData();
    } catch (err) {
      console.error('PaymentRequests.js: Error in handleApprovalAction:', err);
      setError(err.message || 'Failed to process payment request');
    } finally {
      setSubmitting(false);
    }
  };

  const openApprovalModal = (request, action) => {
    setSelectedRequest(request);
    setApprovalData({ action, comments: '' });
    setShowApprovalModal(true);
  };

  const resetForm = () => {
    setFormData({
      fromAccountId: '',
      toAccountId: '',
      amount: '',
      description: '',
      priority: 'Normal'
    });
  };

  const handleRequestFromBudget = async () => {
    try {
      if (userAccounts.length === 0) {
        setError('You need at least one account to request from project budget');
        return;
      }

      // Get the user's first account as default "To Account"
      const userAccount = userAccounts[0];

      // Get the project ID from the user's account
      const projectId = userAccount.projectId;
      if (!projectId) {
        setError('Could not determine project ID from your account');
        return;
      }

      // Get the master account (project budget)
      const masterAccount = await projectService.getMasterAccount(projectId);

      if (!masterAccount) {
        setError('Project budget account not found. Please contact the Project Admin.');
        return;
      }

      // Pre-fill the form with budget request details
      setFormData({
        fromAccountId: masterAccount.id.toString(),
        toAccountId: userAccount.id.toString(),
        amount: '',
        description: 'Budget request from Project Admin',
        priority: 'Normal'
      });

      setShowCreateModal(true);
      
    } catch (error) {
      console.error('PaymentRequests.js: Error in handleRequestFromBudget:', error);
      setError('Failed to access project budget: ' + error.message);
    }
  };

  const getStatusBadge = (status) => {
    const variants = {
      'Pending': 'warning',
      'Approved': 'success',
      'Rejected': 'danger',
      'Expired': 'secondary'
    };
    return <Badge bg={variants[status] || 'secondary'}>{status}</Badge>;
  };

  const getPriorityBadge = (priority) => {
    const variants = {
      'Low': 'info',
      'Normal': 'primary',
      'High': 'warning',
      'Urgent': 'danger'
    };
    return <Badge bg={variants[priority] || 'primary'}>{priority}</Badge>;
  };

  const getFilteredRequests = () => {
    if (filter === 'all') return paymentRequests;
    return paymentRequests.filter(request => 
      request.status.toLowerCase() === filter.toLowerCase()
    );
  };

  const canApprove = (request) => {
    // For budget requests (from master account), Project Admin or the account manager of the from account can approve
    if (request.isFromMasterAccount) {
      const isProjectAdmin = request.projectAdminId === user?.id;
      const isFromAccountManager = request.fromAccountManagerId === user?.id;
      
      // For budget requests, project admin or from account manager can approve even if they "requested" it
      // because the request is for allocating budget TO account managers
      const canApproveBudgetRequest = request.status === 'Pending' && (isProjectAdmin || isFromAccountManager);
      
      return canApproveBudgetRequest;
    }
    
    // For regular payment requests
    const isProjectAdmin = request.projectAdminId === user?.id;
    const isFromAccountManager = request.fromAccountManagerId === user?.id;
    const isRequestedByCurrentUser = request.requestedByUserId === user?.id;
    
    // Project Admin can approve any request in their project, even if they requested it
    // OR the from account manager can approve (but not their own requests unless they are project admin)
    const canApproveRequest = request.status === 'Pending' && 
                             ((isProjectAdmin && isFromAccountManager) || 
                              (isFromAccountManager && !isRequestedByCurrentUser));
    
    return canApproveRequest;
  };

  // Get current user's accounts (accounts they can receive money to)
  const getUserAccounts = () => {
    // Get accounts that belong to current user (where they can receive money)
    // Both ProjectAdmin and AccountManager should only see accounts they own/manage
    // Filter out deleted accounts (isActive === false)
    const userAccounts = accounts.filter(account => 
      account.accountManagerId === user?.id &&
      account.isActive !== false
    );
    
    return userAccounts;
  };

  // Get accounts that can send money (all other accounts except the selected to account)
  const getFromAccounts = () => {
    // If no "To Account" selected, return empty array (user must select "To Account" first)
    if (!formData.toAccountId) {
      return [];
    }

    // Get the selected "To Account"
    const toAccount = accounts.find(a => a.id === parseInt(formData.toAccountId));
    
    if (!toAccount) {
      return [];
    }

    // Show only active accounts from the same project (excluding the selected "To Account")
    const fromAccounts = accounts.filter(account => 
      account.projectId === toAccount.projectId &&
      account.id !== parseInt(formData.toAccountId) &&
      account.isActive !== false
    );
    
    return fromAccounts;
  };

  if (loading) {
    return (
      <Container className="mt-3">
        <div className="text-center">
          <Spinner animation="border" role="status">
            <span className="visually-hidden">Loading payment requests...</span>
          </Spinner>
          <p className="mt-2">Loading payment requests...</p>
          <small className="text-muted">
            If this takes too long, check the browser console for errors.
          </small>
        </div>
      </Container>
    );
  }

  const filteredRequests = getFilteredRequests();
  const userAccounts = getUserAccounts();

  return (
    <Container className="mt-3">
      {/* Header */}
      <Row className="mb-4">
        <Col>
          <div className="d-flex justify-content-between align-items-center">
            <div>
              <h2>
                <i className="fas fa-file-invoice-dollar me-2"></i>
                Payment Requests
              </h2>
              <p className="text-muted mb-0">
                Create and manage payment requests
              </p>
            </div>
            <div>
              <Button 
                variant="primary" 
                onClick={() => {
                  setShowCreateModal(true);
                }}
                disabled={userAccounts.length === 0}
              >
                <i className="fas fa-plus me-2"></i>
                Create Request {userAccounts.length === 0 && '(No accounts available)'}
              </Button>
              
              <Button 
                variant="success" 
                className="ms-2"
                onClick={handleRequestFromBudget}
                disabled={userAccounts.length === 0}
                title="Request money from Project Admin's budget"
              >
                <i className="fas fa-coins me-2"></i>
                Request from Project Budget
              </Button>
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

      {/* Filter Buttons */}
      <Row className="mb-3">
        <Col>
          <Card>
            <Card.Body className="py-2">
              <div className="d-flex align-items-center">
                <span className="me-3">Filter by status:</span>
                <div className="btn-group" role="group">
                  <Button
                    variant={filter === 'all' ? 'primary' : 'outline-primary'}
                    size="sm"
                    onClick={() => setFilter('all')}
                  >
                    All ({paymentRequests.length})
                  </Button>
                  <Button
                    variant={filter === 'pending' ? 'warning' : 'outline-warning'}
                    size="sm"
                    onClick={() => setFilter('pending')}
                  >
                    Pending ({paymentRequests.filter(r => r.status === 'Pending').length})
                  </Button>
                  <Button
                    variant={filter === 'approved' ? 'success' : 'outline-success'}
                    size="sm"
                    onClick={() => setFilter('approved')}
                  >
                    Approved ({paymentRequests.filter(r => r.status === 'Approved').length})
                  </Button>
                  <Button
                    variant={filter === 'rejected' ? 'danger' : 'outline-danger'}
                    size="sm"
                    onClick={() => setFilter('rejected')}
                  >
                    Rejected ({paymentRequests.filter(r => r.status === 'Rejected').length})
                  </Button>
                </div>
              </div>
            </Card.Body>
          </Card>
        </Col>
      </Row>

      {/* Payment Requests List */}
      <Row>
        <Col>
          <Card>
            <Card.Header>
              <h5 className="mb-0">
                <i className="fas fa-list me-2"></i>
                Payment Requests ({filteredRequests.length})
              </h5>
            </Card.Header>
            <Card.Body>
              {filteredRequests.length > 0 ? (
                <Table responsive hover>
                  <thead>
                    <tr>
                      <th>Date</th>
                      <th>From Account</th>
                      <th>To Account</th>
                      <th>Amount</th>
                      <th>Priority</th>
                      <th>Status</th>
                      <th>Requested By</th>
                      <th>Description</th>
                      <th>Actions</th>
                    </tr>
                  </thead>
                  <tbody>
                    {filteredRequests.map((request) => (
                      <tr key={request.id}>
                        <td>
                          <div>
                            <div>{new Date(request.createdDate).toLocaleDateString()}</div>
                            <small className="text-muted">
                              {new Date(request.createdDate).toLocaleTimeString()}
                            </small>
                          </div>
                        </td>
                        <td>
                          <div className="d-flex align-items-center">
                            <i className={`fas fa-university ${request.isFromAccountActive === false ? 'text-muted' : 'text-muted'} me-2`}></i>
                            <div>
                              <span className={request.isFromAccountActive === false ? 'text-decoration-line-through text-muted' : ''}>
                                {request.fromAccountName}
                              </span>
                              {request.isFromAccountActive === false && (
                                <small className="text-danger d-block">
                                  <i className="fas fa-exclamation-triangle me-1"></i>
                                  Account Deleted
                                </small>
                              )}
                            </div>
                          </div>
                        </td>
                        <td>
                          <div className="d-flex align-items-center">
                            <i className={`fas fa-university ${request.isToAccountActive === false ? 'text-muted' : 'text-muted'} me-2`}></i>
                            <div>
                              <span className={request.isToAccountActive === false ? 'text-decoration-line-through text-muted' : ''}>
                                {request.toAccountName}
                              </span>
                              {request.isToAccountActive === false && (
                                <small className="text-danger d-block">
                                  <i className="fas fa-exclamation-triangle me-1"></i>
                                  Account Deleted
                                </small>
                              )}
                            </div>
                          </div>
                        </td>
                        <td>
                          <span className="fw-bold text-success">
                            ${request.amount?.toLocaleString()}
                          </span>
                        </td>
                        <td>{getPriorityBadge(request.priority || 'Normal')}</td>
                        <td>{getStatusBadge(request.status)}</td>
                        <td>{request.requestedByUserName}</td>
                        <td>
                          <span className="text-muted">
                            {request.description || 'No description'}
                          </span>
                        </td>
                        <td>
                          <div className="btn-group btn-group-sm">
                            {canApprove(request) && (
                              <>
                                <Button
                                  variant="outline-success"
                                  size="sm"
                                  onClick={() => openApprovalModal(request, 'approve')}
                                  title="Approve Request"
                                >
                                  <i className="fas fa-check"></i>
                                </Button>
                                <Button
                                  variant="outline-danger"
                                  size="sm"
                                  onClick={() => openApprovalModal(request, 'reject')}
                                  title="Reject Request"
                                >
                                  <i className="fas fa-times"></i>
                                </Button>
                              </>
                            )}
                            <Button
                              variant="outline-primary"
                              size="sm"
                              title="View Details"
                            >
                              <i className="fas fa-eye"></i>
                            </Button>
                          </div>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </Table>
              ) : (
                <div className="text-center py-5">
                  <i className="fas fa-file-invoice-dollar fa-3x text-muted mb-3"></i>
                  <h5>No Payment Requests Found</h5>
                  <p className="text-muted">
                    {filter === 'all' 
                      ? "No payment requests have been created yet."
                      : `No ${filter} payment requests found.`}
                  </p>
                  {userAccounts.length > 0 && (
                    <Button variant="primary" onClick={() => setShowCreateModal(true)}>
                      <i className="fas fa-plus me-2"></i>
                      Create Your First Request
                    </Button>
                  )}
                </div>
              )}
            </Card.Body>
          </Card>
        </Col>
      </Row>

      {/* Create Payment Request Modal */}
      <Modal show={showCreateModal} onHide={() => {
        setShowCreateModal(false);
      }} size="lg">
        <Modal.Header closeButton>
          <Modal.Title>
            {formData.description === 'Budget request from Project Admin' ? (
              <>
                <i className="fas fa-coins me-2"></i>
                Request from Project Budget
              </>
            ) : (
              <>
                <i className="fas fa-plus me-2"></i>
                Create Payment Request
              </>
            )}
          </Modal.Title>
        </Modal.Header>
        <Form onSubmit={handleCreateRequest}>
          <Modal.Body>
            <Row>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>To Account (Your Account) *</Form.Label>
                  <Form.Select
                    value={formData.toAccountId}
                    onChange={(e) => {
                      setFormData({...formData, toAccountId: e.target.value, fromAccountId: ''});
                    }}
                    required
                  >
                    <option value="">Select your account to receive money</option>
                    {getUserAccounts().map(account => (
                      <option key={account.id} value={account.id}>
                        {account.accountName || account.name} - {account.projectName} (${account.balance?.toLocaleString()})
                      </option>
                    ))}
                  </Form.Select>
                </Form.Group>
              </Col>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>From Account (Request Money From) *</Form.Label>
                  <Form.Select
                    value={formData.fromAccountId}
                    onChange={(e) => {
                      setFormData({...formData, fromAccountId: e.target.value});
                    }}
                    required
                    disabled={!formData.toAccountId}
                  >
                    <option value="">
                      {formData.toAccountId 
                        ? "Select account to request money from (same project)" 
                        : "Select 'To Account' first"}
                    </option>
                    {getFromAccounts().map(account => (
                      <option key={account.id} value={account.id}>
                        {account.accountName || account.name} - {account.projectName} (${account.balance?.toLocaleString()})
                      </option>
                    ))}
                  </Form.Select>
                  {formData.toAccountId && getFromAccounts().length === 0 && (
                    <Form.Text className="text-danger">
                      <i className="fas fa-exclamation-triangle me-1"></i>
                      No other active accounts available in this project
                    </Form.Text>
                  )}
                </Form.Group>
              </Col>
            </Row>

            <Row>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>Amount ($) *</Form.Label>
                  <Form.Control
                    type="number"
                    value={formData.amount}
                    onChange={(e) => setFormData({...formData, amount: e.target.value})}
                    placeholder="Enter requested amount"
                    min="0.01"
                    step="0.01"
                    required
                  />
                </Form.Group>
              </Col>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>Priority</Form.Label>
                  <Form.Select
                    value={formData.priority}
                    onChange={(e) => setFormData({...formData, priority: e.target.value})}
                  >
                    <option value="Low">Low Priority</option>
                    <option value="Normal">Normal Priority</option>
                    <option value="High">High Priority</option>
                    <option value="Urgent">Urgent</option>
                  </Form.Select>
                </Form.Group>
              </Col>
            </Row>

            <Form.Group className="mb-3">
              <Form.Label>Description *</Form.Label>
              <Form.Control
                as="textarea"
                rows={4}
                value={formData.description}
                onChange={(e) => setFormData({...formData, description: e.target.value})}
                placeholder="Provide a detailed description for this payment request"
                required
              />
            </Form.Group>

            <Alert variant="info">
              <i className="fas fa-info-circle me-2"></i>
              <strong>Note:</strong> Payment requests require approval from account managers or project admins before funds are transferred.
            </Alert>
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
                  Create Request
                </>
              )}
            </Button>
          </Modal.Footer>
        </Form>
      </Modal>

      {/* Approval Modal */}
      <Modal show={showApprovalModal} onHide={() => setShowApprovalModal(false)}>
        <Modal.Header closeButton>
          <Modal.Title>
            <i className={`fas ${approvalData.action === 'approve' ? 'fa-check text-success' : 'fa-times text-danger'} me-2`}></i>
            {approvalData.action === 'approve' ? 'Approve' : 'Reject'} Payment Request
          </Modal.Title>
        </Modal.Header>
        <Form onSubmit={handleApprovalAction}>
          <Modal.Body>
            <div className="mb-3">
              <h6>Request Details:</h6>
              <ul className="list-unstyled">
                <li><strong>Amount:</strong> ${selectedRequest?.amount?.toLocaleString()}</li>
                <li>
                  <strong>From Account:</strong> 
                  <span className={selectedRequest?.isFromAccountActive === false ? 'text-decoration-line-through text-muted ms-1' : 'ms-1'}>
                    {selectedRequest?.fromAccountName || 'N/A'}
                  </span>
                  {selectedRequest?.isFromAccountActive === false && (
                    <small className="text-danger ms-2">
                      <i className="fas fa-exclamation-triangle me-1"></i>
                      (Account Deleted)
                    </small>
                  )}
                </li>
                <li>
                  <strong>To Account:</strong> 
                  <span className={selectedRequest?.isToAccountActive === false ? 'text-decoration-line-through text-muted ms-1' : 'ms-1'}>
                    {selectedRequest?.toAccountName || 'N/A'}
                  </span>
                  {selectedRequest?.isToAccountActive === false && (
                    <small className="text-danger ms-2">
                      <i className="fas fa-exclamation-triangle me-1"></i>
                      (Account Deleted)
                    </small>
                  )}
                </li>
                <li><strong>Requested By:</strong> {selectedRequest?.requestedByUserName || 'N/A'}</li>
                <li><strong>Project:</strong> {selectedRequest?.projectName || 'N/A'}</li>
                <li><strong>Priority:</strong> {selectedRequest?.priority || 'Normal'}</li>
                <li><strong>Created:</strong> {selectedRequest?.createdDate ? new Date(selectedRequest.createdDate).toLocaleDateString() : 'N/A'}</li>
                <li><strong>Description:</strong> {selectedRequest?.description || 'No description provided'}</li>
              </ul>
            </div>

            <Form.Group className="mb-3">
              <Form.Label>Comments</Form.Label>
              <Form.Control
                as="textarea"
                rows={3}
                value={approvalData.comments}
                onChange={(e) => setApprovalData({...approvalData, comments: e.target.value})}
                placeholder={`Optional comments for ${approvalData.action === 'approve' ? 'approval' : 'rejection'}`}
              />
            </Form.Group>

            <Alert variant={approvalData.action === 'approve' ? 'success' : 'danger'}>
              <i className={`fas ${approvalData.action === 'approve' ? 'fa-check-circle' : 'fa-exclamation-triangle'} me-2`}></i>
              {approvalData.action === 'approve' 
                ? 'Approving this request will initiate the fund transfer immediately.'
                : 'Rejecting this request will cancel it permanently.'}
            </Alert>
          </Modal.Body>
          <Modal.Footer>
            <Button variant="secondary" onClick={() => setShowApprovalModal(false)}>
              Cancel
            </Button>
            <Button 
              variant={approvalData.action === 'approve' ? 'success' : 'danger'} 
              type="submit" 
              disabled={submitting}
            >
              {submitting ? (
                <>
                  <Spinner animation="border" size="sm" className="me-2" />
                  Processing...
                </>
              ) : (
                <>
                  <i className={`fas ${approvalData.action === 'approve' ? 'fa-check' : 'fa-times'} me-2`}></i>
                  {approvalData.action === 'approve' ? 'Approve Request' : 'Reject Request'}
                </>
              )}
            </Button>
          </Modal.Footer>
        </Form>
      </Modal>
    </Container>
  );
};

export default PaymentRequests;