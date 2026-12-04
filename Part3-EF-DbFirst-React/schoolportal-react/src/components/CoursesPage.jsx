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

    return (
        <section id="courses-page" className="card">
            <h1>Courses</h1>
            {!teacher && <p id="readonly-note" className="muted">You are viewing courses in read-only mode.</p>}

            {error && <p id="courses-error" role="alert" className="alert alert-error">{error}</p>}

            {teacher && (
                <form id="course-form" className="course-form" onSubmit={handleSave}>
                    <h2>{editingId ? 'Edit course' : 'Add a course'}</h2>

                    <label htmlFor="course-title">Title</label>
                    <input id="course-title" value={form.title} onChange={change('title')} required maxLength={150} />

                    <label htmlFor="course-description">Description</label>
                    <textarea id="course-description" value={form.description} onChange={change('description')} maxLength={1000} />

                    <label htmlFor="course-credits">Credits (1-10)</label>
                    <input id="course-credits" type="number" min={1} max={10} value={form.credits}
                           onChange={change('credits')} required />

                    <button id="course-submit" type="submit" className="btn btn-primary">
                        {editingId ? 'Save changes' : 'Add course'}
                    </button>
                    {editingId && (
                        <button type="button" className="btn btn-light" onClick={cancelEdit}>Cancel</button>
                    )}
                </form>
            )}

            {loading && <p>Loading...</p>}

            {!loading && courses.length > 0 && (
                <table className="table">
                    <thead>
                        <tr>
                            <th>#</th>
                            <th>Title</th>
                            <th>Description</th>
                            <th>Credits</th>
                            {teacher && <th>Actions</th>}
                        </tr>
                    </thead>
                    <tbody>
                        {courses.map((c) => (
                            <tr key={c.courseId} className="course-row">
                                <td>{c.courseId}</td>
                                <td>{c.title}</td>
                                <td>{c.description}</td>
                                <td>{c.credits}</td>
                                {teacher && (
                                    <td className="actions">
                                        <button className="btn btn-light btn-edit" aria-label={`Edit ${c.title}`}
                                                onClick={() => startEdit(c)}>Edit</button>
                                        <button className="btn btn-danger btn-delete" aria-label={`Delete ${c.title}`}
                                                onClick={() => handleDelete(c)}>Delete</button>
                                    </td>
                                )}
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}

            {!loading && courses.length === 0 && !error && <p className="muted">No courses yet.</p>}
        </section>
    );
}
