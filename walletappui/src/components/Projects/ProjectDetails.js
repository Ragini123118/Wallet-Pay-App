import React, { useState, useEffect, useCallback } from 'react';
import { Container, Row, Col, Card, Alert, Spinner, Badge, Button } from 'react-bootstrap';
import { useParams, Link } from 'react-router-dom';
import * as projectService from '../../services/projectService';

const ProjectDetails = () => {
    const { id } = useParams();
    const [project, setProject] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    const loadProjectDetails = useCallback(async () => {
        try {
            setLoading(true);
            setError('');
            console.log('ProjectDetails.js: Loading project details for ID:', id);
            const data = await projectService.getProjectById(id);
            console.log('ProjectDetails.js: Received project data:', data);
            console.log('ProjectDetails.js: Account count:', data?.accountCount);
            console.log('ProjectDetails.js: Total balance:', data?.totalBalance);
            console.log('ProjectDetails.js: Transaction count:', data?.transactionCount);
            console.log('ProjectDetails.js: Pending requests:', data?.pendingRequests);
            setProject(data);
        } catch (err) {
            console.error('ProjectDetails.js: Error loading project details:', err);
            setError(err.message || 'Failed to load project details');
        } finally {
            setLoading(false);
        }
    }, [id]);

    useEffect(() => {
        loadProjectDetails();
    }, [loadProjectDetails]);

    if (loading) {
        return (
            <Container className="mt-3">
                <div className="text-center">
                    <Spinner animation="border" role="status">
                        <span className="visually-hidden">Loading project details...</span>
                    </Spinner>
                    <p className="mt-2">Loading project details...</p>
                </div>
            </Container>
        );
    }

    if (error) {
        return (
            <Container className="mt-3">
                <Alert variant="danger">
                    <Alert.Heading>Error Loading Project</Alert.Heading>
                    <p>{error}</p>
                    <Link to="/projects" className="btn btn-outline-danger">
                        Back to Projects
                    </Link>
                </Alert>
            </Container>
        );
    }

    if (!project) {
        return (
            <Container className="mt-3">
                <Alert variant="warning">
                    <Alert.Heading>Project Not Found</Alert.Heading>
                    <p>The requested project could not be found.</p>
                    <Link to="/projects" className="btn btn-outline-warning">
                        Back to Projects
                    </Link>
                </Alert>
            </Container>
        );
    }

    return (
        <Container className="mt-3">
            {/* Breadcrumb */}
            <Row className="mb-3">
                <Col>
                    <nav aria-label="breadcrumb">
                        <ol className="breadcrumb">
                            <li className="breadcrumb-item">
                                <Link to="/dashboard">Dashboard</Link>
                            </li>
                            <li className="breadcrumb-item">
                                <Link to="/projects">Projects</Link>
                            </li>
                            <li className="breadcrumb-item active" aria-current="page">
                                {project.name}
                            </li>
                        </ol>
                    </nav>
                </Col>
            </Row>

            {/* Project Header */}
            <Row className="mb-4">
                <Col>
                    <Card className="border-primary">
                        <Card.Header className="bg-primary text-white">
                            <div className="d-flex justify-content-between align-items-center">
                                <div>
                                    <h3 className="mb-1">
                                        <i className="fas fa-project-diagram me-2"></i>
                                        {project.name}
                                    </h3>
                                    <p className="mb-0 opacity-75">
                                        Created by {project.ownerEmail} on {new Date(project.createdAt).toLocaleDateString()}
                                    </p>
                                </div>
                                <Badge bg="light" text="dark" className="fs-6">
                                    Project ID: {project.id}
                                </Badge>
                            </div>
                        </Card.Header>
                        <Card.Body>
                            <Row>
                                <Col md={8}>
                                    <h5>Description</h5>
                                    <p className="text-muted">{project.description}</p>
                                </Col>
                                <Col md={4}>
                                    <h5>Project Details</h5>
                                    <ul className="list-unstyled">
                                        <li><strong>Budget:</strong> <span className="text-success">${project.budget?.toLocaleString()}</span></li>
                                        <li><strong>Start Date:</strong> {new Date(project.startDate).toLocaleDateString()}</li>
                                        <li><strong>End Date:</strong> {new Date(project.endDate).toLocaleDateString()}</li>
                                        <li><strong>Status:</strong>
                                            <Badge bg="success" className="ms-2">Active</Badge>
                                        </li>
                                    </ul>
                                </Col>
                            </Row>
                        </Card.Body>
                    </Card>
                </Col>
            </Row>

            {/* Quick Actions */}
            <Row className="mb-4">
                <Col>
                    <Card>
                        <Card.Header>
                            <h5 className="mb-0">
                                <i className="fas fa-bolt me-2"></i>
                                Quick Actions
                            </h5>
                        </Card.Header>
                        <Card.Body>
                            <div className="d-flex gap-2 flex-wrap">
                                <Button variant="outline-primary" size="sm">
                                    <i className="fas fa-university me-2"></i>
                                    View Accounts
                                </Button>
                                <Button variant="outline-success" size="sm">
                                    <i className="fas fa-plus-circle me-2"></i>
                                    Add Account
                                </Button>
                                <Button variant="outline-info" size="sm">
                                    <i className="fas fa-exchange-alt me-2"></i>
                                    View Transactions
                                </Button>
                                <Button variant="outline-warning" size="sm">
                                    <i className="fas fa-file-invoice-dollar me-2"></i>
                                    Payment Requests
                                </Button>
                                <Button variant="outline-secondary" size="sm">
                                    <i className="fas fa-chart-bar me-2"></i>
                                    Reports
                                </Button>
                            </div>
                        </Card.Body>
                    </Card>
                </Col>
            </Row>

            {/* Project Statistics */}
            <Row className="mb-4">
                <Col md={3} className="mb-3">
                    <Card className="h-100 border-primary stats-card">
                        <Card.Body className="text-center">
                            <div className="text-primary mb-2">
                                <i className="fas fa-university fa-2x"></i>
                            </div>
                            <h5 className="card-title">Accounts</h5>
                            <h3 className="text-primary">{project.accountCount || 0}</h3>
                            <small className="text-muted">Total accounts</small>
                        </Card.Body>
                    </Card>
                </Col>

                <Col md={3} className="mb-3">
                    <Card className="h-100 border-success stats-card">
                        <Card.Body className="text-center">
                            <div className="text-success mb-2">
                                <i className="fas fa-dollar-sign fa-2x"></i>
                            </div>
                            <h5 className="card-title">Balance</h5>
                            <h3 className="text-success">${project.totalBalance?.toLocaleString() || '0'}</h3>
                            <small className="text-muted">Available to allocate</small>
                        </Card.Body>
                    </Card>
                </Col>

                <Col md={3} className="mb-3">
                    <Card className="h-100 border-info stats-card">
                        <Card.Body className="text-center">
                            <div className="text-info mb-2">
                                <i className="fas fa-exchange-alt fa-2x"></i>
                            </div>
                            <h5 className="card-title">Transactions</h5>
                            <h3 className="text-info">{project.transactionCount || 0}</h3>
                            <small className="text-muted">Total transactions</small>
                        </Card.Body>
                    </Card>
                </Col>

                <Col md={3} className="mb-3">
                    <Card className="h-100 border-warning stats-card">
                        <Card.Body className="text-center">
                            <div className="text-warning mb-2">
                                <i className="fas fa-file-invoice-dollar fa-2x"></i>
                            </div>
                            <h5 className="card-title">Pending</h5>
                            <h3 className="text-warning">{project.pendingRequests || 0}</h3>
                            <small className="text-muted">Payment requests</small>
                        </Card.Body>
                    </Card>
                </Col>
            </Row>

            {/* Project Timeline */}
            <Row className="mb-4">
                <Col>
                    <Card>
                        <Card.Header>
                            <h5 className="mb-0">
                                <i className="fas fa-calendar-alt me-2"></i>
                                Project Timeline
                            </h5>
                        </Card.Header>
                        <Card.Body>
                            <div className="row">
                                <div className="col-md-6">
                                    <div className="d-flex align-items-center mb-3">
                                        <div className="me-3">
                                            <i className="fas fa-play-circle text-success fa-2x"></i>
                                        </div>
                                        <div>
                                            <h6 className="mb-1">Project Started</h6>
                                            <p className="mb-0 text-muted">{new Date(project.startDate).toLocaleDateString()}</p>
                                        </div>
                                    </div>
                                </div>
                                <div className="col-md-6">
                                    <div className="d-flex align-items-center mb-3">
                                        <div className="me-3">
                                            <i className="fas fa-flag-checkered text-warning fa-2x"></i>
                                        </div>
                                        <div>
                                            <h6 className="mb-1">Project Deadline</h6>
                                            <p className="mb-0 text-muted">{new Date(project.endDate).toLocaleDateString()}</p>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div className="progress mt-3">
                                <div
                                    className="progress-bar bg-primary"
                                    role="progressbar"
                                    style={{ width: '65%' }}
                                    aria-valuenow="65"
                                    aria-valuemin="0"
                                    aria-valuemax="100"
                                >
                                    65% Complete
                                </div>
                            </div>
                            <small className="text-muted">Project progress based on timeline</small>
                        </Card.Body>
                    </Card>
                </Col>
            </Row>

            {/* Budget Overview */}
            <Row className="mb-4">
                <Col>
                    <Card>
                        <Card.Header>
                            <h5 className="mb-0">
                                <i className="fas fa-chart-pie me-2"></i>
                                Budget Overview
                            </h5>
                        </Card.Header>
                        <Card.Body>
                            <Row>
                                <Col md={6}>
                                    <h6>Budget Allocation</h6>
                                    <div className="mb-3">
                                        <div className="d-flex justify-content-between mb-1">
                                            <span>Total Budget</span>
                                            <span className="fw-bold">${project.budget?.toLocaleString()}</span>
                                        </div>
                                        <div className="d-flex justify-content-between mb-1">
                                            <span>Allocated</span>
                                            <span className="text-success">${project.allocated?.toLocaleString() || '0'}</span>
                                        </div>
                                        <div className="d-flex justify-content-between mb-1">
                                            <span>Spent</span>
                                            <span className="text-danger">${project.spent?.toLocaleString() || '0'}</span>
                                        </div>
                                        <div className="d-flex justify-content-between">
                                            <span>Remaining</span>
                                            <span className="text-info">${(project.budget - (project.allocated || 0)).toLocaleString()}</span>
                                        </div>
                                    </div>
                                </Col>
                                <Col md={6}>
                                    <h6>Spending Progress</h6>
                                    <div className="progress mb-2" style={{ height: '20px' }}>
                                        <div
                                            className="progress-bar bg-success"
                                            role="progressbar"
                                            style={{ width: `${((project.spent || 0) / project.budget) * 100}%` }}
                                        >
                                            {(((project.spent || 0) / project.budget) * 100).toFixed(1)}%
                                        </div>
                                    </div>
                                    <small className="text-muted">
                                        ${project.spent?.toLocaleString() || '0'} of ${project.budget?.toLocaleString()} spent
                                    </small>
                                </Col>
                            </Row>
                        </Card.Body>
                    </Card>
                </Col>
            </Row>

            {/* Navigation Actions */}
            <Row>
                <Col>
                    <div className="d-flex justify-content-between">
                        <Link to="/projects" className="btn btn-outline-secondary">
                            <i className="fas fa-arrow-left me-2"></i>
                            Back to Projects
                        </Link>
                        <div>
                            <Button variant="outline-primary" className="me-2">
                                <i className="fas fa-edit me-2"></i>
                                Edit Project
                            </Button>
                            <Button variant="outline-info">
                                <i className="fas fa-download me-2"></i>
                                Export Report
                            </Button>
                        </div>
                    </div>
                </Col>
            </Row>
        </Container>
    );
};

export default ProjectDetails;