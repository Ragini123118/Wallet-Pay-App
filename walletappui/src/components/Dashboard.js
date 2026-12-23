import React, { useState, useEffect } from 'react';
import { Container, Row, Col, Card, Alert, Spinner, Button, Badge } from 'react-bootstrap';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import * as projectService from '../services/projectService';
 
const Dashboard = () => {
  const [dashboardData, setDashboardData] = useState({
    projects: [],
    accounts: [],
    recentTransactions: [],
    pendingRequests: []
  });
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
 
  const { user, isProjectAdmin, isAccountManager } = useAuth();
 
  useEffect(() => {
    loadDashboardData();
  }, []);
 
  const loadDashboardData = async () => {
    try {
      setLoading(true);
      setError('');
 
      // Load data sequentially to better identify which API call is failing
      let projects = [];
      let accounts = [];
      let transactions = [];
      let paymentRequests = [];
 
      try {
        projects = await projectService.getProjectSummaries();
      } catch (err) {
        console.error('Failed to load project summaries:', err);
      }
 
      try {
        accounts = await projectService.getAccounts();
      } catch (err) {
        console.error('Failed to load accounts:', err);
      }
 
      try {
        transactions = await projectService.getTransactions();
      } catch (err) {
        console.error('Failed to load transactions:', err);
      }
 
      try {
        paymentRequests = await projectService.getPendingPaymentRequests();
      } catch (err) {
        console.error('Failed to load payment requests:', err);
      }
 
      setDashboardData({
        projects: Array.isArray(projects) ? projects : [],
        accounts: Array.isArray(accounts) ? accounts : [],
        recentTransactions: Array.isArray(transactions) ? transactions.slice(0, 5) : [],
        pendingRequests: Array.isArray(paymentRequests) ? paymentRequests : []
      });
    } catch (err) {
      setError('Failed to load dashboard data');
      console.error('Dashboard error:', err);
    } finally {
      setLoading(false);
    }
  };
 
  const getProjectStats = () => {
    const totalBudget = dashboardData.projects.reduce((sum, project) => sum + (project.budget || 0), 0);
   
    // Since we don't use IsActive status, all existing projects are considered active
    const activeProjects = dashboardData.projects.length;
   
    return { totalBudget, activeProjects };
  };
 
  const getAccountStats = () => {
    const totalBalance = dashboardData.accounts.reduce((sum, account) => sum + (account.balance || 0), 0);
    const userAccounts = dashboardData.accounts.filter(account => account.accountManagerId === user?.id).length;
    return { totalBalance, userAccounts };
  };
 
  if (loading) {
    return (
      <Container className="mt-5">
        <div className="text-center">
          <Spinner animation="border" role="status">
            <span className="visually-hidden">Loading dashboard...</span>
          </Spinner>
          <p className="mt-2">Loading your dashboard...</p>
        </div>
      </Container>
    );
  }
 
  if (error) {
    return (
      <Container className="mt-3">
        <Alert variant="danger">
          <Alert.Heading>Error Loading Dashboard</Alert.Heading>
          <p>{error}</p>
          <Button variant="outline-danger" onClick={loadDashboardData}>
            Try Again
          </Button>
        </Alert>
      </Container>
    );
  }
 
  const { totalBudget, activeProjects } = getProjectStats();
  const { totalBalance, userAccounts } = getAccountStats();
 
  return (
    <Container className="mt-3">
      {/* Welcome Section */}
      <Row className="mb-4">
        <Col>
          <Card className="bg-gradient border-0 text-white" style={{ background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)' }}>
            <Card.Body className="py-4">
              <Row className="align-items-center">
                <Col>
                  <h2 className="mb-2">
                    <i className="fas fa-wallet me-3"></i>
                    Welcome to Smart Wallet App, {user?.firstName || user?.username}!
                  </h2>
                  <p className="mb-0 fs-5">
                    <Badge bg="light" text="dark" className="me-2 px-3 py-2">
                      <i className={`fas ${user?.roles?.includes('ProjectAdmin') ? 'fa-user-tie' : 'fa-calculator'} me-2`}></i>
                      {user?.roles?.join(', ') || 'User'}
                    </Badge>
                    Project-oriented financial management at your fingertips
                  </p>
                </Col>
                <Col xs="auto">
                  <div className="text-end">
                    <h4 className="mb-1">{new Date().toLocaleDateString()}</h4>
                    <small className="opacity-75">Last login: {new Date().toLocaleTimeString()}</small>
                  </div>
                </Col>
              </Row>
            </Card.Body>
          </Card>
        </Col>
      </Row>
 
      {/* Stats Cards */}
      <Row className="mb-4">
        <Col lg={3} md={6} className="mb-3">
          <Card className="h-100 border-0 shadow-sm" style={{ borderLeft: '4px solid #007bff' }}>
            <Card.Body className="text-center py-4">
              <div className="text-primary mb-3">
                <i className="fas fa-project-diagram fa-3x"></i>
              </div>
              <h5 className="card-title text-muted">Active Projects</h5>
              <h2 className="text-primary mb-0">{activeProjects}</h2>
              <small className="text-muted">Total projects available</small>
            </Card.Body>
          </Card>
        </Col>
 
        <Col lg={3} md={6} className="mb-3">
          <Card className="h-100 border-0 shadow-sm" style={{ borderLeft: '4px solid #28a745' }}>
            <Card.Body className="text-center py-4">
              <div className="text-success mb-3">
                <i className="fas fa-chart-line fa-3x"></i>
              </div>
              <h5 className="card-title text-muted">Total Budget</h5>
              <h2 className="text-success mb-0">${totalBudget.toLocaleString()}</h2>
              <small className="text-muted">Across all projects</small>
            </Card.Body>
          </Card>
        </Col>
 
        <Col lg={3} md={6} className="mb-3">
          <Card className="h-100 border-0 shadow-sm" style={{ borderLeft: '4px solid #17a2b8' }}>
            <Card.Body className="text-center py-4">
              <div className="text-info mb-3">
                <i className="fas fa-university fa-3x"></i>
              </div>
              <h5 className="card-title text-muted">My Accounts</h5>
              <h2 className="text-info mb-0">{userAccounts}</h2>
              <small className="text-muted">Accounts you manage</small>
            </Card.Body>
          </Card>
        </Col>
 
        <Col lg={3} md={6} className="mb-3">
          <Card className="h-100 border-0 shadow-sm" style={{ borderLeft: '4px solid #ffc107' }}>
            <Card.Body className="text-center py-4">
              <div className="text-warning mb-3">
                <i className="fas fa-clock fa-3x"></i>
              </div>
              <h5 className="card-title text-muted">Pending Requests</h5>
              <h2 className="text-warning mb-0">{dashboardData.pendingRequests.length}</h2>
              <small className="text-muted">Awaiting approval</small>
            </Card.Body>
          </Card>
        </Col>
      </Row>
 
      {/* Balance Overview */}
      <Row className="mb-4">
        <Col>
          <Card className="border-0 shadow-sm">
            <Card.Body className="py-4">
              <Row className="align-items-center">
                <Col>
                  <h4 className="mb-2">
                    <i className="fas fa-wallet me-2 text-success"></i>
                    Total Account Balance
                  </h4>
                  <h1 className="text-success mb-0">${totalBalance.toLocaleString()}</h1>
                  <small className="text-muted">Across {dashboardData.accounts.length} accounts</small>
                </Col>
                <Col xs="auto">
                  <div className="d-flex flex-column align-items-end">
                    <Button variant="success" size="lg" as={Link} to="/transactions" className="mb-2">
                      <i className="fas fa-plus me-2"></i>
                      Make Transaction
                    </Button>
                    <Button variant="outline-primary" as={Link} to="/accounts">
                      <i className="fas fa-eye me-2"></i>
                      View All Accounts
                    </Button>
                  </div>
                </Col>
              </Row>
            </Card.Body>
          </Card>
        </Col>
      </Row>
 
      {/* Quick Actions */}
      <Row className="mb-4">
        <Col>
          <Card className="border-0 shadow-sm">
            <Card.Header className="bg-white border-0 py-3">
              <h5 className="mb-0">
                <i className="fas fa-bolt me-2 text-primary"></i>
                Quick Actions
              </h5>
            </Card.Header>
            <Card.Body className="py-4">
              <Row>
                {isProjectAdmin() && (
                  <>
                    <Col lg={3} md={6} className="mb-3">
                      <Button
                        variant="outline-primary"
                        size="lg"
                        className="w-100 h-100 py-3"
                        as={Link}
                        to="/projects"
                        style={{ borderRadius: '12px' }}
                      >
                        <div>
                          <i className="fas fa-plus-circle fa-2x mb-2 d-block"></i>
                          <strong>Create Project</strong>
                          <small className="d-block text-muted">Start new project</small>
                        </div>
                      </Button>
                    </Col>
                    <Col lg={3} md={6} className="mb-3">
                      <Button
                        variant="outline-info"
                        size="lg"
                        className="w-100 h-100 py-3"
                        as={Link}
                        to="/payment-requests"
                        style={{ borderRadius: '12px' }}
                      >
                        <div>
                          <i className="fas fa-check-circle fa-2x mb-2 d-block"></i>
                          <strong>Approve Requests</strong>
                          <small className="d-block text-muted">Review pending requests</small>
                        </div>
                      </Button>
                    </Col>
                  </>
                )}
                {isAccountManager() && (
                  <>
                    <Col lg={3} md={6} className="mb-3">
                      <Button
                        variant="outline-success"
                        size="lg"
                        className="w-100 h-100 py-3"
                        as={Link}
                        to="/accounts"
                        style={{ borderRadius: '12px' }}
                      >
                        <div>
                          <i className="fas fa-university fa-2x mb-2 d-block"></i>
                          <strong>Manage Accounts</strong>
                          <small className="d-block text-muted">View & create accounts</small>
                        </div>
                      </Button>
                    </Col>
                    <Col lg={3} md={6} className="mb-3">
                      <Button
                        variant="outline-warning"
                        size="lg"
                        className="w-100 h-100 py-3"
                        as={Link}
                        to="/transactions"
                        style={{ borderRadius: '12px' }}
                      >
                        <div>
                          <i className="fas fa-exchange-alt fa-2x mb-2 d-block"></i>
                          <strong>Transfer Funds</strong>
                          <small className="d-block text-muted">Move money between accounts</small>
                        </div>
                      </Button>
                    </Col>
                  </>
                )}
                <Col lg={3} md={6} className="mb-3">
                  <Button
                    variant="outline-info"
                    size="lg"
                    className="w-100 h-100 py-3"
                    as={Link}
                    to="/payment-requests"
                    style={{ borderRadius: '12px' }}
                  >
                    <div>
                      <i className="fas fa-file-invoice-dollar fa-2x mb-2 d-block"></i>
                      <strong>Payment Request</strong>
                      <small className="d-block text-muted">Request fund transfer</small>
                    </div>
                  </Button>
                </Col>
              </Row>
            </Card.Body>
          </Card>
        </Col>
      </Row>
 
      {/* Recent Activity */}
      <Row>
        {/* Recent Transactions */}
        <Col md={6} className="mb-4">
          <Card>
            <Card.Header className="d-flex justify-content-between align-items-center">
              <h5 className="mb-0">
                <i className="fas fa-exchange-alt me-2"></i>
                Recent Transactions
              </h5>
              <Link to="/transactions" className="btn btn-sm btn-outline-primary">
                View All
              </Link>
            </Card.Header>
            <Card.Body>
              {dashboardData.recentTransactions.length > 0 ? (
                <div className="list-group list-group-flush">
                  {dashboardData.recentTransactions.map((transaction, index) => (
                    <div key={index} className="list-group-item px-0 border-0 border-bottom">
                      <div className="d-flex justify-content-between align-items-center">
                        <div>
                          <h6 className="mb-1">{transaction.type || 'Transfer'}</h6>
                          <p className="mb-0 text-muted small">
                            {transaction.fromAccount} → {transaction.toAccount}
                          </p>
                        </div>
                        <div className="text-end">
                          <span className="fw-bold text-success">
                            ${transaction.amount?.toLocaleString()}
                          </span>
                          <br />
                          <small className="text-muted">
                            {new Date(transaction.createdAt).toLocaleDateString()}
                          </small>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              ) : (
                <div className="text-center text-muted py-4">
                  <i className="fas fa-exchange-alt fa-2x mb-3"></i>
                  <p>No recent transactions</p>
                </div>
              )}
            </Card.Body>
          </Card>
        </Col>
 
        {/* Pending Payment Requests */}
        <Col md={6} className="mb-4">
          <Card>
            <Card.Header className="d-flex justify-content-between align-items-center">
              <h5 className="mb-0">
                <i className="fas fa-file-invoice-dollar me-2"></i>
                Pending Requests
              </h5>
              <Link to="/payment-requests" className="btn btn-sm btn-outline-warning">
                View All
              </Link>
            </Card.Header>
            <Card.Body>
              {dashboardData.pendingRequests.length > 0 ? (
                <div className="list-group list-group-flush">
                  {dashboardData.pendingRequests.slice(0, 5).map((request, index) => (
                    <div key={index} className="list-group-item px-0 border-0 border-bottom">
                      <div className="d-flex justify-content-between align-items-center">
                        <div>
                          <h6 className="mb-1">{request.description || 'Payment Request'}</h6>
                          <p className="mb-0 text-muted small">
                            From: {request.requestedBy}
                          </p>
                        </div>
                        <div className="text-end">
                          <span className="fw-bold text-warning">
                            ${request.amount?.toLocaleString()}
                          </span>
                          <br />
                          <Badge bg="warning" text="dark">
                            Pending
                          </Badge>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              ) : (
                <div className="text-center text-muted py-4">
                  <i className="fas fa-file-invoice-dollar fa-2x mb-3"></i>
                  <p>No pending requests</p>
                </div>
              )}
            </Card.Body>
          </Card>
        </Col>
      </Row>
    </Container>
  );
};
 
export default Dashboard;