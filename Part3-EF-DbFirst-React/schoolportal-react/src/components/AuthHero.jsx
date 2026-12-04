/** The coloured welcome panel shown beside the login and register forms. */
export default function AuthHero({ heading, text }) {
    return (
        <aside className="auth-hero">
            <h2>{heading}</h2>
            <p>{text}</p>
            <ul>
                <li>Students browse the course catalogue</li>
                <li>Teachers create, edit and remove courses</li>
                <li>Secure sign-in with JWT and hashed passwords</li>
            </ul>
        </aside>
    );
}
