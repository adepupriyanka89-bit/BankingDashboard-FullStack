import { useEffect, useState } from 'react'
import './App.css'

type Transaction = {
    id: number
    description: string
    amount: number
    type: string
    category: string
    transactionDate: string
}

type AccountSummary = {
    accountBalance: number
    totalIncome: number
    totalExpenses: number
    transactionCount: number
}

const API_URL = 'https://localhost:7069/api/Transactions'

const formatCurrency = (amount: number) =>
    amount.toLocaleString('en-US', {
        style: 'currency',
        currency: 'USD'
    })

function App() {
    const [searchText, setSearchText] = useState('')
    const [transactions, setTransactions] = useState<Transaction[]>([])
    const [summary, setSummary] = useState<AccountSummary | null>(null)
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState('')

    useEffect(() => {
        const loadDashboard = async () => {
            try {
                // Fetch transactions and account summary concurrently to reduce loading time.
                const [transactionsResponse, summaryResponse] =
                    await Promise.all([
                        fetch(API_URL),
                        fetch(`${API_URL}/summary`)
                    ])

                if (!transactionsResponse.ok || !summaryResponse.ok) {
                    throw new Error('Failed to load dashboard data')
                }

                const transactionsData: Transaction[] =
                    await transactionsResponse.json()

                const summaryData: AccountSummary =
                    await summaryResponse.json()

                setTransactions(transactionsData)
                setSummary(summaryData)
            } catch {
                setError('Unable to load dashboard data from the API.')
            } finally {
                setLoading(false)
            }
        }

        loadDashboard()
    }, [])

    // Apply case-insensitive search without modifying the original transaction list.
    const filteredTransactions = transactions.filter(
        (transaction) =>
            transaction.description
                .toLowerCase()
                .includes(searchText.toLowerCase())
    )

    return (
        <main className="dashboard" aria-labelledby="dashboard-title">

            <header>
                <h1 id="dashboard-title">
                    Welcome to Banking Dashboard
                </h1>
                <p>Your banking information in one place.</p>
            </header>

            <div role="status" aria-live="polite">
                {loading && <p>Loading dashboard...</p>}
            </div>

            {error && <p role="alert">{error}</p>}

            <section
                className="balance-card"
                aria-labelledby="balance-title"
            >
                <h2 id="balance-title">Total Account Balance</h2>

                <p className="summary-amount">
                    {summary
                        ? formatCurrency(summary.accountBalance)
                        : 'Unavailable'}
                </p>

                <p>Checking Account</p>
            </section>

            <div className="summary-cards">

                <section
                    className="income-card"
                    aria-labelledby="income-title"
                >
                    <h2 id="income-title">Total Income</h2>

                    <p className="summary-amount">
                        {summary
                            ? formatCurrency(summary.totalIncome)
                            : 'Unavailable'}
                    </p>

                    <p>All transactions</p>
                </section>

                <section
                    className="expense-card"
                    aria-labelledby="expense-title"
                >
                    <h2 id="expense-title">Total Expenses</h2>

                    <p className="summary-amount">
                        {summary
                            ? formatCurrency(summary.totalExpenses)
                            : 'Unavailable'}
                    </p>

                    <p>All transactions</p>
                </section>

            </div>

            <section
                className="transactions-section"
                aria-labelledby="transactions-title"
                aria-busy={loading}
            >
                <h2 id="transactions-title">
                    Recent Transactions
                </h2>

                {summary && (
                    <p>
                        Total Transactions: {summary.transactionCount}
                    </p>
                )}

                <label htmlFor="transaction-search">
                    Search transactions
                </label>

                <input
                    id="transaction-search"
                    type="search"
                    placeholder="Search by description..."
                    aria-describedby="search-help"
                    value={searchText}
                    onChange={(e) => setSearchText(e.target.value)}
                />

                <p id="search-help" className="search-help">
                    Enter a transaction description to filter results.
                </p>

                {/* Announce updated search results to screen reader users. */}
                <div role="status" aria-live="polite" aria-atomic="true">
                    {!loading && !error && (
                        <p>
                            Showing {filteredTransactions.length} of{' '}
                            {transactions.length} transactions.
                        </p>
                    )}
                </div>

                {!loading && !error && (
                    <>
                        <table>
                            <caption className="sr-only">
                                Banking transaction history
                            </caption>

                            <thead>
                                <tr>
                                    <th scope="col">Description</th>
                                    <th scope="col">Type</th>
                                    <th scope="col">Amount</th>
                                </tr>
                            </thead>

                            <tbody>
                                {filteredTransactions.map((transaction) => (
                                    <tr key={transaction.id}>
                                        <td>{transaction.description}</td>

                                        <td>
                                            <span
                                                className={
                                                    transaction.type === 'Credit'
                                                        ? 'credit-label'
                                                        : 'debit-label'
                                                }
                                            >
                                                {transaction.type}
                                            </span>
                                        </td>

                                        {/* Use explicit signs to distinguish credits and debits without relying on color alone. */}
                                        <td
                                            className={
                                                transaction.type === 'Credit'
                                                    ? 'credit-amount'
                                                    : 'debit-amount'
                                            }
                                        >
                                            {transaction.type === 'Credit'
                                                ? '+'
                                                : '-'}
                                            {formatCurrency(transaction.amount)}
                                        </td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>

                        {filteredTransactions.length === 0 && (
                            <p>No transactions found.</p>
                        )}
                    </>
                )}

            </section>
        </main>
    )
}

export default App