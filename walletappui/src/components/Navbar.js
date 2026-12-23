import React from 'react';
import { Navbar, Nav, NavDropdown, Container } from 'react-bootstrap';
import { LinkContainer } from 'react-router-bootstrap';
import { useAuth } from '../context/AuthContext';
import { useNavigate } from 'react-router-dom';

const NavigationBar = () => {
  const { isAuthenticated, user, logout, isProjectAdmin } = useAuth();
    const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <Navbar bg="primary" variant="dark" expand="lg" className="mb-3">
      <Container>
        <LinkContainer to="/dashboard">
          <Navbar.Brand>
            <i className="fas fa-wallet me-2"></i>
            Wallet App
          </Navbar.Brand>
        </LinkContainer>
        
        <Navbar.Toggle aria-controls="basic-navbar-nav" />
        <Navbar.Collapse id="basic-navbar-nav">
          {isAuthenticated && (
            <Nav className="me-auto">
              <LinkContainer to="/dashboard">
                <Nav.Link>
                  <i className="fas fa-tachometer-alt me-1"></i>
                  Dashboard
                </Nav.Link>
              </LinkContainer>
              
              <LinkContainer to="/projects">
                <Nav.Link>
                  <i className="fas fa-project-diagram me-1"></i>
                  Projects
                </Nav.Link>
              </LinkContainer>
              
              <LinkContainer to="/accounts">
                <Nav.Link>
                  <i className="fas fa-university me-1"></i>
                  Accounts
                </Nav.Link>
              </LinkContainer>
        
              {isProjectAdmin() && (
              <LinkContainer to="/project-accounts">
                <Nav.Link>
                  <i className="fas fa-cogs me-1"></i>
                  Manage Accounts
                  </Nav.Link>
                </LinkContainer>
              )}

              <LinkContainer to="/transactions">
                <Nav.Link>
                  <i className="fas fa-exchange-alt me-1"></i>
                  Transactions
                </Nav.Link>
              </LinkContainer>
           
              
              <LinkContainer to="/payment-requests">
                <Nav.Link>
                  <i className="fas fa-file-invoice-dollar me-1"></i>
                  Payment Requests
                </Nav.Link>
              </LinkContainer>
              
              <LinkContainer to="/role-test">
                <Nav.Link>
                  <i className="fas fa-user-shield me-1"></i>
                  Role Test
                </Nav.Link>
              </LinkContainer>
              
              <LinkContainer to="/debug-auth">
                <Nav.Link>
                  <i className="fas fa-bug me-1"></i>
                  Debug
                </Nav.Link>
              </LinkContainer>
            </Nav>
           )} 
          
          <Nav className="ms-auto">
            {
            isAuthenticated ?
           (
              <NavDropdown 
                title={
                  <>
                    <i className="fas fa-user me-1"></i>
                     {user?.email}
                    <span className="badge bg-secondary ms-2">{user?.role}</span> 
                  </>
                } 
                id="user-nav-dropdown"
              >
                <NavDropdown.Item>
                  <i className="fas fa-user-edit me-1"></i>
                  Profile
                </NavDropdown.Item>
                <NavDropdown.Item>
                  <i className="fas fa-cog me-1"></i>
                  Settings
                </NavDropdown.Item>
                <NavDropdown.Divider />
                <NavDropdown.Item onClick={handleLogout}>
                  <i className="fas fa-sign-out-alt me-1"></i>
                  Logout
                </NavDropdown.Item>
              </NavDropdown>
            ) : (
              <>
                <LinkContainer to="/login">
                  <Nav.Link>
                    <i className="fas fa-sign-in-alt me-1"></i>
                    Login
                  </Nav.Link>
                </LinkContainer>
                <LinkContainer to="/register">
                  <Nav.Link>
                    <i className="fas fa-user-plus me-1"></i>
                    Register
                  </Nav.Link>
                </LinkContainer>
              </>
            )}
          </Nav>
        </Navbar.Collapse>
      </Container>
    </Navbar>
  );
};

export default NavigationBar;