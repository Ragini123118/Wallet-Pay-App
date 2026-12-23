import React, { useState, useEffect } from 'react';
import { Container, Row, Col, Card, Form, Button, Alert, Spinner } from 'react-bootstrap';
import { Link, useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
const Login = () => {

    const [showPassword, setShowPassword] = useState(false);
  
  const { login, isAuthenticated, loading, error, clearError } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  
  const from = location.state?.from?.pathname || '/dashboard';
   useEffect(() => {
    if (isAuthenticated) {
      navigate(from, { replace: true });
    }
  }, [isAuthenticated, navigate, from]);
  const togglePasswordVisibility = () => {
    setShowPassword(!showPassword);
  }
  useEffect(() => {
    clearError();
  }, []); // Remove clearError dependency to prevent infinite loop

  const [formData, setFormData] = useState({
    username: '',
    password: ''
  });
    const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };
const handleSubmit = async (e) => {
    e.preventDefault();
    const result = await login(formData.username, formData.password);
    console.log('Login result:', result);
    if (result.success) {

    //  navigate(from, { replace: true });
        navigate('/dashboard');
    }
  };

  return (
    <Container fluid className="min-vh-100 d-flex align-items-center" style={{ backgroundColor: '#f8f9fa' }}>
      <Row className="w-100 justify-content-center">
        <Col md={6} lg={5} xl={4}>
          <div className="text-center mb-4">
            <div className="mb-3">
              <i className="fas fa-wallet fa-3x text-primary"></i>
            </div>
            <h2 className="fw-bold text-dark">Smart Wallet App</h2>
            <p className="text-muted">Project-Oriented Financial Management</p>
          </div>
          
          <Card className="shadow-lg border-0">
            <Card.Header className="bg-gradient bg-primary text-white text-center border-0 py-3">
              <h4 className="mb-0 fw-bold">
                <i className="fas fa-sign-in-alt me-2"></i>
                Sign In
              </h4>
            </Card.Header>
            <Card.Body className="p-4">
              {
              /*error &&
               (
                <Alert variant="danger" dismissible onClose={clearError} className="border-0">
                  <i className="fas fa-exclamation-triangle me-2"></i>
                  {error}
                </Alert>
              )}*/}
              {/* <Form> */}
            <Form onSubmit={handleSubmit}> 
                <Form.Group className="mb-3">
                  <Form.Label className="fw-semibold">
                    <i className="fas fa-user me-2 text-primary"></i>
                    Username
                  </Form.Label>
                  <Form.Control
                    type="text"
                    name="username"
                    value={formData.username}
                     onChange={handleChange}
                    placeholder="Enter your username"
                    required
                    autoComplete="username"
                    className="form-control-lg"
                    style={{ borderRadius: '8px' }}
                  />
                </Form.Group>

                <Form.Group className="mb-4">
                  <Form.Label className="fw-semibold">
                    <i className="fas fa-lock me-2 text-primary"></i>
                    Password
                  </Form.Label>
                  <div className="position-relative">
                    <Form.Control
                    //   type={showPassword ? 'text' : 'password'}
                     type="password"   
                                    name="password"
                      value={formData.password}
                      onChange={handleChange}
                      placeholder="Enter your password"
                      required
                      autoComplete="current-password"
                      className="form-control-lg"
                      style={{ borderRadius: '8px', paddingRight: '45px' }}
                    />
                    <Button
                      variant="link"
                      size="sm"
                      className="position-absolute top-50 end-0 translate-middle-y me-2 text-muted"
                      style={{ border: 'none', background: 'none', zIndex: 10 }}
                     onClick={togglePasswordVisibility}
                      type="button"
                    >
                      <i className={`fas ${showPassword ? 'fa-eye-slash' : 'fa-eye'}`}></i>
                    </Button>
                  </div>
                </Form.Group>

                <div className="d-grid mb-3">
                  <Button
                    variant="primary"
                    type="submit"
                    disabled={loading}
                    size="lg"
                    className="py-3"
                    style={{ borderRadius: '8px' }}
                  >
                    {loading ? (
                      <>
                        <Spinner
                          as="span"
                          animation="border"
                          size="sm"
                          role="status"
                          className="me-2"
                        />
                        Signing in...
                      </>
                    ) : (
                      <>
                        <i className="fas fa-sign-in-alt me-2"></i>
                        Sign In
                      </>
                    )}
                  </Button>
                </div>
              </Form>

              <div className="text-center">
                <p className="mb-2">
                  Don't have an account?{' '}
                  <Link to="/register" className="text-decoration-none fw-semibold">
                    Create Account
                  </Link>
                </p>
                <small className="text-muted">
                  <i className="fas fa-shield-alt me-1"></i>
                  Secure & Encrypted Login
                </small>
              </div>
            </Card.Body>
          </Card>

          <div className="text-center mt-4">
            <div className="row">
              <div className="col-6">
                <div className="bg-white p-3 rounded shadow-sm">
                  <i className="fas fa-user-tie fa-2x text-primary mb-2"></i>
                  <h6 className="mb-1">Project Admin</h6>
                  <small className="text-muted">Manage Projects & Budgets</small>
                </div>
              </div>
              <div className="col-6">
                <div className="bg-white p-3 rounded shadow-sm">
                  <i className="fas fa-calculator fa-2x text-success mb-2"></i>
                  <h6 className="mb-1">Account Manager</h6>
                  <small className="text-muted">Handle Transactions</small>
                </div>
              </div>
            </div>
          </div>
        </Col>
      </Row>
    </Container>
  );
};

export default Login;