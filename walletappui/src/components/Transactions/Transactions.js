import React, { useState, useEffect } from 'react';
import { Container, Row, Col, Card, Button, Table, Modal, Form, Alert, Spinner, Badge } from 'react-bootstrap';
import { useAuth } from '../../context/AuthContext';
import * as projectService from '../../services/projectService';

const Transactions = () => {
  const [transactions, setTransactions] = useState([]);
  const [accounts, setAccounts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [showTransferModal, setShowTransferModal] = useState(false);
  const [formData, setFormData] = useState({
    fromAccountId: '',
    toAccountId: '',
    amount: '',
    description: ''
  });
  const [submitting, setSubmitting] = useState(false);
  const [filter, setFilter] = useState('all');

  const { user } = useAuth();

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      setError('');
      
      const [transactionsData, accountsData, paymentRequestsData] = await Promise.all([
        projectService.getTransactions(),
        projectService.getAllAccessibleAccounts(), // Get all accessible accounts for better name resolution
        projectService.getPaymentRequests() // Fetch payment requests to include approved ones
      ]);
      
      // Note: The backend API doesn't return fromAccountId/toAccountId for transactions
      // This means account names must be populated by the backend
      // For now, we'll use the transactions as-is from the API
      const enrichedTransactions = transactionsData || [];
      
      // Filter approved payment requests and convert them to transaction format
      const approvedPaymentTransactions = (paymentRequestsData || [])
        .filter(pr => pr.status === 'Approved')
        .map(pr => ({
          id: `pr-${pr.id}`, // Prefix to avoid ID conflicts
          type: 'PaymentRequest',
          fromAccountName: pr.fromAccountName,
          toAccountName: pr.toAccountName,
          amount: pr.amount,
          description: pr.description || 'Payment request transfer',
          createdDate: pr.approvedDate || pr.lastModifiedDate || pr.createdDate,
          status: 'Completed'
        }));
      
      // Merge regular transactions with approved payment request transactions
      const allTransactions = [...enrichedTransactions, ...approvedPaymentTransactions];
      
      // Sort by date (newest first)
      allTransactions.sort((a, b) => new Date(b.createdDate) - new Date(a.createdDate));
      
      setTransactions(allTransactions);
      setAccounts(accountsData || []);
    } catch (err) {
      console.error('Transactions.js: Error loading data:', err);
      setError(err.message || 'Failed to load transactions');
    } finally {
      setLoading(false);
    }
  };

  const handleTransfer = async (e) => {
    e.preventDefault();
    
    if (formData.fromAccountId === formData.toAccountId) {
      setError('Source and destination accounts cannot be the same');
      return;
    }

    setSubmitting(true);

    try {
      const transferData = {
        fromAccountId: parseInt(formData.fromAccountId),
        toAccountId: parseInt(formData.toAccountId),
        amount: parseFloat(formData.amount),
        description: formData.description
      };

      await projectService.transfer(transferData);
      setShowTransferModal(false);
      resetForm();
      loadData();
    } catch (err) {
      setError(err.message || 'Failed to process transfer');
    } finally {
      setSubmitting(false);
    }
  };

  const resetForm = () => {
    setFormData({
      fromAccountId: '',
      toAccountId: '',
      amount: '',
      description: ''
    });
  };

  const getTransactionTypeBadge = (type) => {
    const variants = {
      'Deposit': 'success',
      'Transfer': 'primary', 
      'Withdrawal': 'warning',
      'PaymentRequest': 'info'
    };
    return <Badge bg={variants[type] || 'secondary'}>{type}</Badge>;
  };

  const getFilteredTransactions = () => {
    if (filter === 'all') return transactions;
    
    // Handle the PaymentRequest type (backend sends "PaymentRequest", frontend uses "paymentrequest")
    const normalizedFilter = filter.toLowerCase().replace('-', '');
    
    return transactions.filter(transaction => {
      const transactionType = transaction.type?.toLowerCase().replace('-', '');
      return transactionType === normalizedFilter;
    });
  };

  const getUserAccounts = () => {
    // Filter to get only active accounts owned by current user
    return accounts.filter(account => 
      account.accountManagerId === user?.id &&
      account.isActive !== false
    );
  };

  const getToAccounts = () => {
    // If no from account selected, show all active accounts
    if (!formData.fromAccountId) {
      return accounts.filter(account => account.isActive !== false);
    }

    // Get the selected from account
    const fromAccount = accounts.find(a => a.id.toString() === formData.fromAccountId);
    
    if (!fromAccount) {
      return accounts.filter(account => account.isActive !== false);
    }

    // Filter to show only active accounts from the same project (excluding the from account itself)
    return accounts.filter(account => 
      account.projectId === fromAccount.projectId &&
      account.id.toString() !== formData.fromAccountId &&
      account.isActive !== false
    );
  };

  const filteredTransactions = getFilteredTransactions();
  const userAccounts = getUserAccounts();

  if (loading) {
    return (
      <Container className="mt-3">
        <div className="text-center">
          <Spinner animation="border" role="status">
            <span className="visually-hidden">Loading transactions...</span>
          </Spinner>
          <p className="mt-2">Loading transactions...</p>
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
                <i className="fas fa-exchange-alt me-2"></i>
                Transactions
              </h2>
              <p className="text-muted mb-0">
                View and manage your financial transactions
              </p>
            </div>
            <Button 
              variant="primary" 
              onClick={() => setShowTransferModal(true)}
              disabled={userAccounts.length < 2}
            >
              <i className="fas fa-exchange-alt me-2"></i>
              Transfer Funds
            </Button>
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
                <span className="me-3">Filter by type:</span>
                <div className="btn-group" role="group">
                  <Button
                    variant={filter === 'all' ? 'primary' : 'outline-primary'}
                    size="sm"
                    onClick={() => setFilter('all')}
                  >
                    All ({transactions.length})
                  </Button>
                  <Button
                    variant={filter === 'deposit' ? 'success' : 'outline-success'}
                    size="sm"
                    onClick={() => setFilter('deposit')}
                  >
                    Deposits ({transactions.filter(t => t.type?.toLowerCase() === 'deposit').length})
                  </Button>
                  <Button
                    variant={filter === 'transfer' ? 'primary' : 'outline-primary'}
                    size="sm"
                    onClick={() => setFilter('transfer')}
                  >
                    Transfers ({transactions.filter(t => t.type?.toLowerCase() === 'transfer').length})
                  </Button>
                  <Button
                    variant={filter === 'withdrawal' ? 'warning' : 'outline-warning'}
                    size="sm"
                    onClick={() => setFilter('withdrawal')}
                  >
                    Withdrawals ({transactions.filter(t => t.type?.toLowerCase() === 'withdrawal').length})
                  </Button>
                  <Button
                    variant={filter === 'paymentrequest' ? 'info' : 'outline-info'}
                    size="sm"
                    onClick={() => setFilter('paymentrequest')}
                  >
                    Payments ({transactions.filter(t => t.type?.toLowerCase().replace('-', '') === 'paymentrequest').length})
                  </Button>
                </div>
              </div>
            </Card.Body>
          </Card>
        </Col>
      </Row>

      {/* Transactions List */}
      <Row>
        <Col>
          <Card>
            <Card.Header>
              <h5 className="mb-0">
                <i className="fas fa-list me-2"></i>
                Transaction History ({filteredTransactions.length})
              </h5>
            </Card.Header>
            <Card.Body>
              {filteredTransactions.length > 0 ? (
                <Table responsive hover>
                  <thead>
                    <tr>
                      <th>Date</th>
                      <th>Type</th>
                      <th>From Account</th>
                      <th>To Account</th>
                      <th>Amount</th>
                      <th>Description</th>
                      <th>Status</th>
                    </tr>
                  </thead>
                  <tbody>
                    {filteredTransactions.map((transaction) => (
                      <tr key={transaction.id}>
                        <td>
                          <div>
                            <div>{new Date(transaction.createdDate).toLocaleDateString()}</div>
                            <small className="text-muted">
                              {new Date(transaction.createdDate).toLocaleTimeString()}
                            </small>
                          </div>
                        </td>
                        <td>{getTransactionTypeBadge(transaction.type)}</td>
                        <td>
                          <div className="d-flex align-items-center">
                            <i className="fas fa-university text-muted me-2"></i>
                            {transaction.fromAccountName || 'External'}
                          </div>
                        </td>
                        <td>
                          <div className="d-flex align-items-center">
                            <i className="fas fa-university text-muted me-2"></i>
                            {transaction.toAccountName || 'External'}
                          </div>
                        </td>
                        <td>
                          <span className={`fw-bold ${
                            transaction.type === 'Deposit' || transaction.type === 'PaymentRequest' ? 'text-success' : 
                            transaction.type === 'Withdrawal' ? 'text-danger' : 'text-primary'
                          }`}>
                            {(transaction.type === 'Withdrawal') ? '-' : '+'}
                            ${transaction.amount?.toLocaleString()}
                          </span>
                        </td>
                        <td>
                          <span className="text-muted">
                            {transaction.description || 'No description'}
                          </span>
                        </td>
                        <td>
                          <Badge bg={transaction.status === 'Completed' ? 'success' : 'warning'}>
                            {transaction.status || 'Completed'}
                          </Badge>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </Table>
              ) : (
                <div className="text-center py-5">
                  <i className="fas fa-exchange-alt fa-3x text-muted mb-3"></i>
                  <h5>No Transactions Found</h5>
                  <p className="text-muted">
                    {filter === 'all' 
                      ? "No transactions have been recorded yet."
                      : `No ${filter} transactions found.`}
                  </p>
                  {userAccounts.length >= 2 && (
                    <Button variant="primary" onClick={() => setShowTransferModal(true)}>
                      <i className="fas fa-exchange-alt me-2"></i>
                      Make Your First Transfer
                    </Button>
                  )}
                </div>
              )}
            </Card.Body>
          </Card>
        </Col>
      </Row>

      {/* Transfer Modal */}
      <Modal show={showTransferModal} onHide={() => setShowTransferModal(false)} size="lg">
        <Modal.Header closeButton>
          <Modal.Title>
            <i className="fas fa-exchange-alt me-2"></i>
            Transfer Funds
          </Modal.Title>
        </Modal.Header>
        <Form onSubmit={handleTransfer}>
          <Modal.Body>
            <Row>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>From Account *</Form.Label>
                  <Form.Select
                    value={formData.fromAccountId}
                    onChange={(e) => setFormData({...formData, fromAccountId: e.target.value, toAccountId: ''})}
                    required
                  >
                    <option value="">Select source account</option>
                    {userAccounts.map(account => (
                      <option key={account.id} value={account.id}>
                        {account.name || account.accountName} (${account.balance?.toLocaleString()})
                      </option>
                    ))}
                  </Form.Select>
                </Form.Group>
              </Col>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>To Account *</Form.Label>
                  <Form.Select
                    value={formData.toAccountId}
                    onChange={(e) => setFormData({...formData, toAccountId: e.target.value})}
                    required
                    disabled={!formData.fromAccountId}
                  >
                    <option value="">
                      {formData.fromAccountId 
                        ? "Select destination account (same project)" 
                        : "Select source account first"}
                    </option>
                    {getToAccounts().map(account => (
                      <option 
                        key={account.id} 
                        value={account.id}
                      >
                        {account.name || account.accountName} - {account.projectName} (${account.balance?.toLocaleString()})
                      </option>
                    ))}
                  </Form.Select>
                  {formData.fromAccountId && getToAccounts().length === 0 && (
                    <Form.Text className="text-danger">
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
                    placeholder="Enter transfer amount"
                    min="0.01"
                    step="0.01"
                    required
                  />
                  {formData.fromAccountId && (
                    <Form.Text className="text-muted">
                      Available: ${accounts.find(a => a.id.toString() === formData.fromAccountId)?.balance?.toLocaleString() || '0'}
                    </Form.Text>
                  )}
                </Form.Group>
              </Col>
              <Col md={6}>
                <Form.Group className="mb-3">
                  <Form.Label>Transfer Fee</Form.Label>
                  <Form.Control
                    type="text"
                    value="$0.00"
                    disabled
                  />
                  <Form.Text className="text-muted">
                    No transfer fees for internal transfers
                  </Form.Text>
                </Form.Group>
              </Col>
            </Row>

            <Form.Group className="mb-3">
              <Form.Label>Description</Form.Label>
              <Form.Control
                as="textarea"
                rows={3}
                value={formData.description}
                onChange={(e) => setFormData({...formData, description: e.target.value})}
                placeholder="Optional description for this transfer"
              />
            </Form.Group>

            {formData.amount && formData.fromAccountId && (
              <Alert variant="info">
                <div className="d-flex justify-content-between">
                  <span>Transfer Amount:</span>
                  <strong>${parseFloat(formData.amount).toLocaleString()}</strong>
                </div>
                <div className="d-flex justify-content-between">
                  <span>Transfer Fee:</span>
                  <strong>$0.00</strong>
                </div>
                <hr className="my-2" />
                <div className="d-flex justify-content-between">
                  <span>Total Deducted:</span>
                  <strong>${parseFloat(formData.amount).toLocaleString()}</strong>
                </div>
              </Alert>
            )}
          </Modal.Body>
          <Modal.Footer>
            <Button variant="secondary" onClick={() => setShowTransferModal(false)}>
              Cancel
            </Button>
            <Button variant="primary" type="submit" disabled={submitting}>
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

export default Transactions;