import { useCallback, useEffect, useState } from 'react';
import * as courseService from '../services/courseService';
import { isTeacher } from '../services/session';

const EMPTY_FORM = { title: '', description: '', credits: 3 };

/**
 * Students: read-only list.
 * Teachers: list + add / edit / delete controls.
 * (The API enforces the same rule; hiding buttons is only for a clean UI.)
 */
export default function CoursesPage() {
    const teacher = isTeacher();

    const [courses, setCourses] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [form, setForm] = useState(EMPTY_FORM);
    const [editingId, setEditingId] = useState(null);

    const load = useCallback(async () => {
        setLoading(true);
        setError(null);
        try {
            setCourses(await courseService.getAll());
        } catch (err) {
            setCourses([]);
            setError(err.message);
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        load();
    }, [load]);

    function cancelEdit() {
        setEditingId(null);
        setForm(EMPTY_FORM);
    }

    function startEdit(course) {
        setEditingId(course.courseId);
        setForm({ title: course.title, description: course.description || '', credits: course.credits });
    }

    async function handleSave(event) {
        event.preventDefault();
        if (!teacher) return;
        setError(null);
        const payload = { title: form.title, description: form.description, credits: Number(form.credits) };
        try {
            if (editingId) {
                await courseService.update(editingId, payload);
            } else {
                await courseService.create(payload);
            }
            cancelEdit();
            await load();
        } catch (err) {
            setError(err.message);
        }
    }

    async function handleDelete(course) {
        if (!teacher) return;
        setError(null);
        try {
            await courseService.remove(course.courseId);
            await load();
        } catch (err) {
            setError(err.message);
        }
    }

    const change = (field) => (e) => setForm({ ...form, [field]: e.target.value });
    const totalCredits = courses.reduce((sum, c) => sum + (Number(c.credits) || 0), 0);

    return (
        <section id="courses-page">
            <div className="page-header">
                <h1>Courses</h1>
                <p className="muted">
                    {teacher ? 'Create, edit and remove courses in the catalogue.' : 'Browse the courses offered this term.'}
                </p>
            </div>

            {!teacher && <p id="readonly-note" className="notice">You are viewing courses in read-only mode.</p>}
            {error && <p id="courses-error" role="alert" className="alert alert-error">{error}</p>}

            <div className="stats">
                <div className="stat">
                    <span className="stat-label">Courses</span>
                    <span className="stat-value">{loading ? '–' : courses.length}</span>
                </div>
                <div className="stat">
                    <span className="stat-label">Total credits</span>
                    <span className="stat-value">{loading ? '–' : totalCredits}</span>
                </div>
                <div className="stat">
                    <span className="stat-label">Your access</span>
                    <span className="stat-value text">{teacher ? 'Full access (CRUD)' : 'View only'}</span>
                </div>
            </div>

            <div className={teacher ? 'layout with-form' : 'layout'}>
                {teacher && (
                    <form id="course-form" className="card course-form" onSubmit={handleSave}>
                        <h2>{editingId ? 'Edit course' : 'Add a course'}</h2>
                        <p className="muted small">{editingId ? `Editing course #${editingId}` : 'New courses appear in the table straight away.'}</p>

                        <label htmlFor="course-title">Title</label>
                        <input id="course-title" value={form.title} onChange={change('title')} required maxLength={150} />

                        <label htmlFor="course-description">Description</label>
                        <textarea id="course-description" value={form.description} onChange={change('description')} maxLength={1000} />

                        <label htmlFor="course-credits">Credits (1-10)</label>
                        <input id="course-credits" type="number" min={1} max={10} value={form.credits}
                               onChange={change('credits')} required />

                        <div className="form-actions">
                            <button id="course-submit" type="submit" className="btn btn-primary">
                                {editingId ? 'Save changes' : 'Add course'}
                            </button>
                            {editingId && (
                                <button type="button" className="btn btn-light" onClick={cancelEdit}>Cancel</button>
                            )}
                        </div>
                    </form>
                )}

                <div className="card table-card">
                    <div className="card-header">
                        <h2>Course catalogue</h2>
                    </div>

                    {loading && <p className="muted pad">Loading...</p>}

                    {!loading && courses.length > 0 && (
                        <table className="table">
                            <thead>
                                <tr>
                                    <th>#</th>
                                    <th>Title</th>
                                    <th>Description</th>
                                    <th>Credits</th>
                                    {teacher && <th className="actions">Actions</th>}
                                </tr>
                            </thead>
                            <tbody>
                                {courses.map((c) => (
                                    <tr key={c.courseId} className="course-row">
                                        <td className="cell-id">{c.courseId}</td>
                                        <td className="cell-title">{c.title}</td>
                                        <td className="cell-desc">{c.description}</td>
                                        <td><span className="pill">{c.credits}</span></td>
                                        {teacher && (
                                            <td className="actions">
                                                <button className="btn btn-light btn-sm btn-edit" aria-label={`Edit ${c.title}`}
                                                        onClick={() => startEdit(c)}>Edit</button>
                                                <button className="btn btn-danger btn-sm btn-delete" aria-label={`Delete ${c.title}`}
                                                        onClick={() => handleDelete(c)}>Delete</button>
                                            </td>
                                        )}
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    )}

                    {!loading && courses.length === 0 && !error && (
                        <div className="empty">
                            <p className="empty-title">No courses yet.</p>
                            <p className="muted">{teacher ? 'Add the first course with the form.' : 'Check back soon.'}</p>
                        </div>
                    )}
                </div>
            </div>
        </section>
    );
}
