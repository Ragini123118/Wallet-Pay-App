import React, { useState } from 'react';
import { Container, Row, Col, Card, Form, Button, Alert, Spinner } from 'react-bootstrap';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
const Register = () => {
  const { register } = useAuth();
   const [loading, setLoading] = useState(false);
     const navigate = useNavigate();
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
    const [formData, setFormData] = useState({
    username: '',
    firstName: '',
    lastName: '',
    email: '',
    password: '',
    confirmPassword: '',
    role: 'AccountManager'
  });
   const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
    // Clear errors when user starts typing
    setError('');
  };
  const validateForm = () => {
    if (formData.password !== formData.confirmPassword) {
      setError('Passwords do not match');
      return false;
    }
    if (formData.password.length < 6) {
      setError('Password must be at least 6 characters long');
      return false;
    }
    return true;
  };
  const handleSubmit = async (e) => {
    e.preventDefault();
    
    if (!validateForm()) {
      return;
    }
        setLoading(true);
    setError('');
    
    try {
      const userData = {
        username: formData.username,
        firstName: formData.firstName,
        lastName: formData.lastName,
        email: formData.email,
        password: formData.password,
        role: formData.role
      };

      console.log('Sending registration data:', userData);
      const result = await register(userData);
     // const result = { success: true, message: 'Registration successful' }; // Mocked result
      if (result.success) {
        setSuccess(result.message || 'Registration successful! Please login with your credentials.');
        setTimeout(() => {
          navigate('/login');
        }, 2000);
      }
      else{
        alert('Registration failed: ' + (result.message || 'Unknown error'));   
      }
    } catch (error) {
      console.error('Registration error:', error);
      setError(error.message || 'Registration failed');
    } finally {
      setLoading(false);
    }

  //  alert('Registration form submitted');
  };

   return (
    <Container fluid className="min-vh-100 d-flex align-items-center" style={{ backgroundColor: '#f8f9fa' }}>
      <Row className="w-100 justify-content-center">
        <Col md={8} lg={6} xl={5}>
          <div className="text-center mb-4">
            <div className="mb-3">
              <i className="fas fa-wallet fa-3x text-success"></i>
            </div>
            <h2 className="fw-bold text-dark">Join Smart Wallet App</h2>
            <p className="text-muted">Create your account and start managing projects</p>
          </div>

          <Card className="shadow-lg border-0">
            <Card.Header className="bg-gradient bg-success text-white text-center border-0 py-3">
              <h4 className="mb-0 fw-bold">
                <i className="fas fa-user-plus me-2"></i>
                Create Account
              </h4>
            </Card.Header>
            <Card.Body className="p-4">
              
             {/*  error && 
              (
                <Alert variant="danger" dismissible onClose={() => setError('')} className="border-0">
                  <i className="fas fa-exclamation-triangle me-2"></i>
                  {error}
                </Alert>
              ) */}

             {/*  {success && (
                <Alert variant="success" className="border-0">
                  <i className="fas fa-check-circle me-2"></i>
                  {success}
                </Alert>
              )} */}
               {/* <Form> */}
              <Form onSubmit={handleSubmit}> 
                <Row>
                  <Col md={6}>
                    <Form.Group className="mb-3">
                      <Form.Label className="fw-semibold">
                        <i className="fas fa-user me-2 text-success"></i>
                        First Name
                      </Form.Label>
                      <Form.Control
                        type="text"
                        name="firstName"
                        value={formData.firstName}
                       onChange={handleChange}
                        placeholder="Enter first name"
                        required
                        style={{ borderRadius: '8px' }}
                      />
                    </Form.Group>
                  </Col>
                  <Col md={6}>
                    <Form.Group className="mb-3">
                      <Form.Label className="fw-semibold">
                        <i className="fas fa-user me-2 text-success"></i>
                        Last Name
                      </Form.Label>
                      <Form.Control
                        type="text"
                        name="lastName"
                        value={formData.lastName}
                       onChange={handleChange}
                        placeholder="Enter last name"
                        required
                        style={{ borderRadius: '8px' }}
                      />
                    </Form.Group>
                  </Col>
                </Row>

                <Form.Group className="mb-3">
                  <Form.Label className="fw-semibold">
                    <i className="fas fa-at me-2 text-success"></i>
                    Username
                  </Form.Label>
                  <Form.Control
                    type="text"
                    name="username"
                    value={formData.username}
                 onChange={handleChange}
                    placeholder="Choose a unique username"
                    required
                    style={{ borderRadius: '8px' }}
                  />
                </Form.Group>

                <Form.Group className="mb-3">
                  <Form.Label className="fw-semibold">
                    <i className="fas fa-envelope me-2 text-success"></i>
                    Email Address
                  </Form.Label>
                  <Form.Control
                    type="email"
                    name="email"
                    value={formData.email}
                    onChange={handleChange}
                    placeholder="Enter your email address"
                    required
                    style={{ borderRadius: '8px' }}
                  />
                </Form.Group>

                <Form.Group className="mb-3">
                  <Form.Label className="fw-semibold">
                    <i className="fas fa-user-tag me-2 text-success"></i>
                    Role
                  </Form.Label>
                  <Form.Select
                    name="role"
                    value={formData.role}
                    onChange={handleChange}
                    required
                    style={{ borderRadius: '8px' }}
                  >
                    <option value="AccountManager">Account Manager</option>
                    <option value="ProjectAdmin">Project Admin</option>
                  </Form.Select>
                  <Form.Text className="text-muted">
                   {/*  <i className="fas fa-info-circle me-1"></i>
                    {roleDescriptions[formData.role]} */}
                  </Form.Text>
                </Form.Group>

                <Row>
                  <Col md={6}>
                    <Form.Group className="mb-3">
                      <Form.Label className="fw-semibold">
                        <i className="fas fa-lock me-2 text-success"></i>
                        Password
                      </Form.Label>
                      <Form.Control
                        type="password"
                        name="password"
                        value={formData.password}
                        onChange={handleChange}
                        placeholder="Create password"
                        required
                        style={{ borderRadius: '8px' }}
                      />
                      <Form.Text className="text-muted">
                        Minimum 6 characters
                      </Form.Text>
                    </Form.Group>
                  </Col>
                  <Col md={6}>
                    <Form.Group className="mb-4">
                      <Form.Label className="fw-semibold">
                        <i className="fas fa-lock me-2 text-success"></i>
                        Confirm Password
                      </Form.Label>
                      <Form.Control
                        type="password"
                        name="confirmPassword"
                        value={formData.confirmPassword}
                        onChange={handleChange}
                        placeholder="Confirm password"
                        required
                        style={{ borderRadius: '8px' }}
                      />
                    </Form.Group>
                  </Col>
                </Row>

                <div className="d-grid mb-3">
                  <Button
                    variant="success"
                    type="submit"
                    // disabled={loading}
                    size="lg"
                    className="py-3"
                    style={{ borderRadius: '8px' }}
                  >
                    {/* {loading ? ( */}
                      {false ? (
                      <>
                        <Spinner
                          as="span"
                          animation="border"
                          size="sm"
                          role="status"
                          className="me-2"
                        />
                        Creating Account...
                      </>
                    ) : (
                      <>
                        <i className="fas fa-user-plus me-2"></i>
                        Create Account
                      </>
                    )}
                  </Button>
                </div>
              </Form>

              <div className="text-center">
                <p className="mb-0">
                  Already have an account?{' '}
                  <Link to="/login" className="text-decoration-none fw-semibold">
                    Sign In
                  </Link>
                </p>
              </div>
            </Card.Body>
          </Card>
        </Col>
      </Row>
    </Container>
  );
};

export default Register;