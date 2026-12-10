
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

    const filteredTransactions = transactions.filter(
        (transaction) =>
            transaction.description
                .toLowerCase()
                .includes(searchText.toLowerCase())
    )

    return (
        <div className="dashboard">
            <h1>Welcome to Banking Dashboard</h1>
            <p>Your banking information in one place.</p>

            {loading && <p role="status">Loading dashboard...</p>}

            {error && <p role="alert">{error}</p>}

            <div className="balance-card">
                <h3>Total Account Balance</h3>
                <h2>
                    {summary
                        ? formatCurrency(summary.accountBalance)
                        : '—'}
                </h2>
                <p>Checking Account</p>
            </div>

            <div className="summary-cards">
                <div className="income-card">
                    <h3>Total Income</h3>
                    <h2>
                        {summary
                            ? formatCurrency(summary.totalIncome)
                            : '—'}
                    </h2>
                    <p>All transactions</p>
                </div>

                <div className="expense-card">
                    <h3>Total Expenses</h3>
                    <h2>
                        {summary
                            ? formatCurrency(summary.totalExpenses)
                            : '—'}
                    </h2>
                    <p>All transactions</p>
                </div>
            </div>

            <div className="transactions-section">
                <h2>Recent Transactions</h2>

                {summary && (
                    <p>Total Transactions: {summary.transactionCount}</p>
                )}

                <input
                    type="text"
                    aria-label="Search transactions"
                    placeholder="Search transactions..."
                    value={searchText}
                    onChange={(e) => setSearchText(e.target.value)}
                />

                {!loading && !error && (
                    <>
                        <table>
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
            </div>
        </div>
    )
}

export default App
