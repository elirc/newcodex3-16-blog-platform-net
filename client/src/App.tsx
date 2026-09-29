import { useMemo, useState } from "react";

type Role = "Author" | "Editor" | "Admin";
type PostStatus = "Draft" | "InReview" | "ChangesRequested" | "Approved" | "Published" | "Archived";
type CommentStatus = "Pending" | "Approved" | "Rejected";

type Post = {
  id: string;
  title: string;
  author: string;
  status: PostStatus;
  excerpt: string;
};

type Comment = {
  id: string;
  postTitle: string;
  body: string;
  guestName: string;
  status: CommentStatus;
};

const initialPosts: Post[] = [
  { id: "p1", title: "A Practical Guide to Editorial Workflows", author: "Maya Chen", status: "Published", excerpt: "Borrow newsroom review patterns without slowing down." },
  { id: "p2", title: "Designing Author Pages That Feel Human", author: "Leo Martins", status: "InReview", excerpt: "More than a reverse-chronological list." },
  { id: "p3", title: "Moderation Patterns for Small Communities", author: "Maya Chen", status: "Draft", excerpt: "Queues, trust, and escalation." }
];

const initialComments: Comment[] = [
  { id: "c1", postTitle: "A Practical Guide to Editorial Workflows", body: "Needs a source link?", guestName: "Priya", status: "Pending" },
  { id: "c2", postTitle: "A Practical Guide to Editorial Workflows", body: "This made our review process click.", guestName: "Ari", status: "Approved" }
];

export default function App() {
  const [role, setRole] = useState<Role>("Editor");
  const [posts, setPosts] = useState(initialPosts);
  const [comments, setComments] = useState(initialComments);

  const queue = useMemo(() => posts.filter((post) => ["InReview", "ChangesRequested", "Approved"].includes(post.status)), [posts]);
  const moderationQueue = useMemo(() => comments.filter((comment) => comment.status === "Pending"), [comments]);

  function transitionPost(id: string, status: PostStatus) {
    setPosts((current) => current.map((post) => post.id === id ? { ...post, status } : post));
  }

  function moderateComment(id: string, status: CommentStatus) {
    setComments((current) => current.map((comment) => comment.id === id ? { ...comment, status } : comment));
  }

  return (
    <main className="shell">
      <header className="toolbar">
        <div>
          <h1>Editorial Console</h1>
          <span>ASP.NET Core API + React client</span>
        </div>
        <select value={role} onChange={(event) => setRole(event.target.value as Role)} aria-label="Active role">
          <option value="Author">Author</option>
          <option value="Editor">Editor</option>
          <option value="Admin">Admin</option>
        </select>
      </header>

      <section className="grid">
        <section>
          <h2>Public Posts</h2>
          {posts.filter((post) => post.status === "Published").map((post) => (
            <article className="card" key={post.id}>
              <strong>{post.title}</strong>
              <span>{post.author}</span>
              <p>{post.excerpt}</p>
            </article>
          ))}
        </section>

        <section>
          <h2>Review Queue</h2>
          {queue.map((post) => (
            <article className="card" key={post.id}>
              <strong>{post.title}</strong>
              <span>{post.status}</span>
              <div className="actions">
                {role !== "Author" && post.status === "InReview" && <button onClick={() => transitionPost(post.id, "Approved")}>Approve</button>}
                {role !== "Author" && post.status === "Approved" && <button onClick={() => transitionPost(post.id, "Published")}>Publish</button>}
                {role !== "Author" && post.status === "InReview" && <button onClick={() => transitionPost(post.id, "ChangesRequested")}>Request changes</button>}
                {role === "Author" && post.status === "ChangesRequested" && <button onClick={() => transitionPost(post.id, "InReview")}>Resubmit</button>}
              </div>
            </article>
          ))}
        </section>

        <section>
          <h2>Moderation</h2>
          {moderationQueue.map((comment) => (
            <article className="card" key={comment.id}>
              <strong>{comment.guestName}</strong>
              <span>{comment.postTitle}</span>
              <p>{comment.body}</p>
              <div className="actions">
                {role !== "Author" && <button onClick={() => moderateComment(comment.id, "Approved")}>Approve</button>}
                {role !== "Author" && <button onClick={() => moderateComment(comment.id, "Rejected")}>Reject</button>}
              </div>
            </article>
          ))}
        </section>
      </section>
    </main>
  );
}
