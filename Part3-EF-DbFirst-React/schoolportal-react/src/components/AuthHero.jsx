/** The coloured welcome panel shown beside the login and register forms. */
export default function AuthHero({ heading, text }) {
    return (
        <aside className="auth-hero">
            <h2>{heading}</h2>
            <p>{text}</p>
            <ul>
                <li>See every course on offer this term</li>
                <li>Keep track of credits at a glance</li>
                <li>Teachers keep the course list up to date</li>
            </ul>
        </aside>
    );
}
